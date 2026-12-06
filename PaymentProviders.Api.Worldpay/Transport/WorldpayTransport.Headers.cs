using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Worldpay.Transport;

internal sealed partial class WorldpayTransport
{
	public IDictionary<string, string> Headers(WorldpayRequestOptions? requestOptions) =>
		new Dictionary<string, string> { ["WP-Api-Version"] = requestOptions?.ApiVersion ?? _settings.ApiVersion };

	static partial void Annotate(WorldpayResponse response, HttpResponseHeaders headers)
	{
		if (headers.TryGetValues("WP-CorrelationId", out var values))
			response.CorrelationId = values.FirstOrDefault();
	}

	private static WorldpayError ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body) is JObject json)
		{
			try
			{
				var error = json.ToObject<WorldpayError>(JsonSerializer.Create(JsonSettings));
				if (error != null && (error.ErrorName != null || error.Message != null))
					return error;
			}
			catch (JsonException)
			{
				// the body is kept as text below
			}
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static WorldpayError Unreadable(string message) => new() { Message = message };
}
