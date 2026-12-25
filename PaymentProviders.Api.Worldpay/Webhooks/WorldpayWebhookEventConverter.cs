using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Worldpay.Models;
using PaymentProviders.Api.Worldpay.Transport;

namespace PaymentProviders.Api.Worldpay.Webhooks;

/// <summary>Reads the body of a webhook into a <see cref="WebhookEvent"/>.</summary>
internal sealed class WorldpayWebhookEventConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(WebhookEvent);

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		// Timestamps stay as the text Worldpay wrote.
		reader.DateParseHandling = DateParseHandling.None;
		var json = JObject.Load(reader);
		var details = json["eventDetails"] as JObject;
		return new WebhookEvent
		{
			EventId = Text(json["eventId"]),
			EventTimestamp = Text(json["eventTimestamp"]),
			Type = Text(details?["type"]),
			TransactionReference = Text(details?["transactionReference"]),
			Details = FreeFormMapConverter.From(details)
		};
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		throw new NotSupportedException();

	private static string? Text(JToken? token) => token == null || token.Type == JTokenType.Null ? null : (string?)token;
}