using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Refit;

namespace PaymentProviders.Api.Worldpay.Transport;

internal sealed partial class WorldpayTransport
{
	internal static readonly JsonSerializerSettings JsonSettings = new()
	{
		NullValueHandling = NullValueHandling.Ignore,
		DateParseHandling = DateParseHandling.None
	};

	private readonly WorldpayApiSettings _settings;

	private readonly Func<string, HttpClient> _client;

	public WorldpayTransport(WorldpayApiSettings settings, Func<string, HttpClient> client)
	{
		_settings = settings;
		_client = client;
		CreateApis(client, new RefitSettings { ContentSerializer = new NewtonsoftJsonContentSerializer(JsonSettings) });
	}

	public async Task<WorldpayResponse<T>> SendAsync<T>(Task<ApiResponse<T>> call)
	{
		using var response = await call.ConfigureAwait(false);

		var result = Start<WorldpayResponse<T>>(response.StatusCode, response.Headers);
		if (!response.IsSuccessStatusCode)
			Fail(result, response.Error?.Content);
		else if (response.Error != null)
			result.Error = Unreadable(response.Error.InnerException?.Message ?? response.Error.Message);
		else
			result.Value = response.Content;

		return result;
	}

	public async Task<WorldpayResponse> SendEmptyAsync(Task<ApiResponse<string>> call)
	{
		using var response = await call.ConfigureAwait(false);

		var result = Start<WorldpayResponse>(response.StatusCode, response.Headers);
		if (!response.IsSuccessStatusCode)
			Fail(result, response.Error?.Content);

		return result;
	}

	/// <summary>An answer that is a file.</summary>
	public async Task<WorldpayResponse<byte[]>> SendBytesAsync(Task<ApiResponse<HttpContent>> call)
	{
		using var response = await call.ConfigureAwait(false);

		var result = Start<WorldpayResponse<byte[]>>(response.StatusCode, response.Headers);
		if (!response.IsSuccessStatusCode)
			Fail(result, response.Error?.Content);
		else if (response.Content != null)
			result.Value = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);

		return result;
	}

	/// <summary>Sends a request built by hand to the address named <paramref name="baseName"/> and reads the JSON answer.</summary>
	public async Task<WorldpayResponse<T>> SendRequestAsync<T>(string baseName, HttpRequestMessage request, WorldpayRequestOptions? requestOptions, CancellationToken cancellationToken)
	{
		using (request)
		{
			// A header the request already carries is kept.
			foreach (var header in Headers(requestOptions).Where(header => !request.Headers.Contains(header.Key)))
				request.Headers.TryAddWithoutValidation(header.Key, header.Value);

			var client = _client(baseName);
			request.RequestUri = new Uri(client.BaseAddress!.AbsoluteUri.TrimEnd('/') + "/" + request.RequestUri!.OriginalString.TrimStart('/'));
			using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
			var body = response.Content == null ? "" : await response.Content.ReadAsStringAsync().ConfigureAwait(false);

			var result = Start<WorldpayResponse<T>>(response.StatusCode, response.Headers);
			if (!response.IsSuccessStatusCode)
			{
				Fail(result, body);
				return result;
			}

			try
			{
				result.Value = JsonConvert.DeserializeObject<T>(body, JsonSettings);
			}
			catch (JsonException ex)
			{
				result.Error = Unreadable(ex.Message);
			}

			return result;
		}
	}

	public static StringContent Json(object value) =>
		new(JsonConvert.SerializeObject(value, JsonSettings), Encoding.UTF8, "application/json");

	private static TResponse Start<TResponse>(HttpStatusCode status, HttpResponseHeaders headers) where TResponse : WorldpayResponse, new()
	{
		var result = new TResponse { StatusCode = status };
		Annotate(result, headers);
		return result;
	}

	static partial void Annotate(WorldpayResponse response, HttpResponseHeaders headers);

	private static void Fail(WorldpayResponse result, string? body) => result.Error = ParseError(body, result.StatusCode);

	/// <summary>The body as a JSON object, or <c>null</c> when it is something else.</summary>
	private static JObject? ReadObject(string? body)
	{
		try
		{
			return string.IsNullOrEmpty(body) ? null : JsonConvert.DeserializeObject<JObject>(body!, JsonSettings);
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
