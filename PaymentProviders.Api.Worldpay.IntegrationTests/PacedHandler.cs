using System.Net;

namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>
/// Sends the requests of the tests one at a time with a pause between them, and waits and tries again when the API
/// answers 429, so a run never floods the sandbox.
/// </summary>
public sealed class PacedHandler : DelegatingHandler
{
	private static readonly SemaphoreSlim Gate = new(1, 1);
	private static DateTime _last = DateTime.MinValue;
	private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(400);
	private const int MaxRetries = 3;

	public PacedHandler(HttpMessageHandler inner) : base(inner)
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		for (var attempt = 0; ; attempt++)
		{
			await Gate.WaitAsync(cancellationToken);
			try
			{
				var wait = _last + Interval - DateTime.UtcNow;
				if (wait > TimeSpan.Zero)
					await Task.Delay(wait, cancellationToken);
				_last = DateTime.UtcNow;
			}
			finally
			{
				Gate.Release();
			}

			var response = await base.SendAsync(request, cancellationToken);
			if (response.StatusCode != (HttpStatusCode)429 || attempt >= MaxRetries || request.Content != null && !request.Content.Headers.ContentLength.HasValue)
				return response;

			var delay = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(5 * (attempt + 1));
			response.Dispose();
			await Task.Delay(delay > TimeSpan.FromSeconds(60) ? TimeSpan.FromSeconds(60) : delay, cancellationToken);
		}
	}
}
