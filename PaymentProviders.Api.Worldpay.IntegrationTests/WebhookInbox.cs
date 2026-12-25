using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>One request the provider sent to the webhook address.</summary>
public sealed record WebhookDelivery(long Sequence, DateTimeOffset ReceivedAt, string Query, Dictionary<string, string> Headers, byte[] Body)
{
	/// <summary>The body as text.</summary>
	public string Text => Encoding.UTF8.GetString(Body);

	/// <summary>The value of a header, whatever its casing; null when the request did not carry it.</summary>
	public string? Header(string name) =>
		Headers.FirstOrDefault(header => string.Equals(header.Key, name, StringComparison.OrdinalIgnoreCase)).Value;
}

/// <summary>
/// A public address a provider can deliver webhooks to while the tests run. <c>WEBHOOK_INBOX_URL</c> names an inbox
/// that accepts requests at <c>{url}/{channel}</c> and streams them, as server-sent events, to whoever reads the same
/// address with the <c>WEBHOOK_INBOX_TOKEN</c> bearer token. Every run uses a channel of its own. The address is
/// never written to the test output.
/// </summary>
public sealed class WebhookInbox : IAsyncDisposable
{
	private const string TimeFormat = "yyyyMMddHHmmss";

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

	private readonly HttpClient _http = new() { Timeout = Timeout.InfiniteTimeSpan };
	private readonly CancellationTokenSource _stop = new();
	private readonly List<WebhookDelivery> _received = new();
	private readonly SemaphoreSlim _arrived = new(0);
	private readonly TaskCompletionSource _listening = new(TaskCreationOptions.RunContinuationsAsynchronously);
	private Task _reading = Task.CompletedTask;
	private int _lastStatus;

	private WebhookInbox(string url, string token)
	{
		Url = url;
		_http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
	}

	private static string? BaseUrl => Environment.GetEnvironmentVariable("WEBHOOK_INBOX_URL")?.Trim().TrimEnd('/');

	private static string? Token => Environment.GetEnvironmentVariable("WEBHOOK_INBOX_TOKEN")?.Trim();

	/// <summary>Whether an inbox is configured.</summary>
	public static bool IsConfigured => !string.IsNullOrEmpty(BaseUrl) && !string.IsNullOrEmpty(Token);

	/// <summary>The address to register at the provider.</summary>
	public string Url { get; }

	/// <summary>Starts listening on a new channel and returns once the inbox confirms it.</summary>
	public static Task<WebhookInbox> ConnectAsync(string provider) =>
		ConnectToChannelAsync($"{provider}-{DateTime.UtcNow.ToString(TimeFormat)}-{Guid.NewGuid().ToString("N")[..8]}");

	/// <summary>Starts listening on a channel that was named beforehand, for a provider that is told its webhook address outside the API.</summary>
	public static async Task<WebhookInbox> ConnectToChannelAsync(string channel)
	{
		var inbox = new WebhookInbox($"{BaseUrl}/{channel}", Token!);
		inbox._reading = Task.Run(inbox.ReadAsync);
		if (await Task.WhenAny(inbox._listening.Task, Task.Delay(TimeSpan.FromSeconds(30))) != inbox._listening.Task)
		{
			await inbox.DisposeAsync();
			throw new InvalidOperationException($"The webhook inbox did not accept the listener (last status {inbox._lastStatus}).");
		}
		return inbox;
	}

	/// <summary>The first delivery that matches, whether it has arrived already or arrives within the time given.</summary>
	public async Task<WebhookDelivery> WaitForAsync(Func<WebhookDelivery, bool> match, TimeSpan timeout, string what)
	{
		var deadline = DateTime.UtcNow + timeout;
		while (true)
		{
			WebhookDelivery[] received;
			lock (_received)
				received = _received.ToArray();

			var delivery = received.FirstOrDefault(match);
			if (delivery != null)
				return delivery;

			var left = deadline - DateTime.UtcNow;
			if (left <= TimeSpan.Zero || !await _arrived.WaitAsync(left))
				throw new AssertionException($"No delivery of {what} within {timeout.TotalSeconds:0} s ({received.Length} other deliveries arrived).");
		}
	}

	public async ValueTask DisposeAsync()
	{
		_stop.Cancel();
		await _reading;
		_http.Dispose();
		_stop.Dispose();
		_arrived.Dispose();
	}

	/// <summary>Reads the stream and connects again when it breaks, asking for what arrived in between.</summary>
	private async Task ReadAsync()
	{
		long last = 0;
		while (!_stop.IsCancellationRequested)
		{
			try
			{
				using var request = new HttpRequestMessage(HttpMethod.Get, Url);
				if (last > 0)
					request.Headers.Add("Last-Event-ID", last.ToString());

				using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, _stop.Token);
				_lastStatus = (int)response.StatusCode;
				response.EnsureSuccessStatusCode();

				using var reader = new StreamReader(await response.Content.ReadAsStreamAsync(_stop.Token));
				while (await reader.ReadLineAsync(_stop.Token) is { } line)
				{
					_listening.TrySetResult();
					if (!line.StartsWith("data:", StringComparison.Ordinal))
						continue;

					var delivery = JsonSerializer.Deserialize<WebhookDelivery>(line.AsSpan(5), Json)!;
					last = delivery.Sequence;
					lock (_received)
						_received.Add(delivery);
					_arrived.Release();
				}
			}
			catch (Exception) when (!_stop.IsCancellationRequested)
			{
				// The message of a network error names the host, so it is dropped and the connection is tried again.
			}
			catch (OperationCanceledException)
			{
				return;
			}

			try
			{
				await Task.Delay(TimeSpan.FromSeconds(1), _stop.Token);
			}
			catch (OperationCanceledException)
			{
				return;
			}
		}
	}
}
