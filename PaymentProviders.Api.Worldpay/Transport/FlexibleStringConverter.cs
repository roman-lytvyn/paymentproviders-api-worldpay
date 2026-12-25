using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Worldpay.Transport;

/// <summary>
/// Reads any JSON value as text: a string as it is, a number or boolean in invariant form, an object or an array as its
/// JSON text. A text that is a JSON object or an array is written back as JSON.
/// </summary>
internal sealed class FlexibleStringConverter : JsonConverter<string>
{
	public override string? ReadJson(JsonReader reader, Type objectType, string? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		var token = JToken.Load(reader);
		return token.Type switch
		{
			JTokenType.Null or JTokenType.Undefined => null,
			JTokenType.String => (string?)token,
			JTokenType.Object or JTokenType.Array => token.ToString(Formatting.None),
			_ => token.ToString(Formatting.None).Trim('"'),
		};
	}

	public override void WriteJson(JsonWriter writer, string? value, JsonSerializer serializer) => Write(writer, value);

	internal static void Write(JsonWriter writer, string? value)
	{
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		var trimmed = value.TrimStart();
		if (trimmed.StartsWith("{", StringComparison.Ordinal) || trimmed.StartsWith("[", StringComparison.Ordinal))
		{
			try
			{
				JToken.Parse(value).WriteTo(writer);
				return;
			}
			catch (JsonReaderException)
			{
			}
		}
		writer.WriteValue(value);
	}
}
