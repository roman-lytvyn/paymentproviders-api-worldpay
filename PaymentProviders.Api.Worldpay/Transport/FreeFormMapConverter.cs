using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Worldpay.Transport;

/// <summary>
/// Reads a JSON object whose values have no fixed shape into a dictionary of text: a string as it is, a number or boolean
/// in invariant form, a nested object or array as its JSON text. Text that is a JSON object or an array is written back
/// as JSON.
/// </summary>
internal sealed class FreeFormMapConverter : JsonConverter<Dictionary<string, string>>
{
	public override Dictionary<string, string>? ReadJson(JsonReader reader, Type objectType, Dictionary<string, string>? existingValue, bool hasExistingValue, JsonSerializer serializer) =>
		From(JToken.Load(reader));

	internal static Dictionary<string, string>? From(JToken? token)
	{
		if (token == null || token.Type is JTokenType.Null or JTokenType.Undefined)
			return null;
		var map = new Dictionary<string, string>();
		if (token is not JObject obj)
			return map;
		foreach (var property in obj.Properties())
		{
			var value = property.Value;
			map[property.Name] = value.Type switch
			{
				JTokenType.Null or JTokenType.Undefined => null!,
				JTokenType.String => (string)value!,
				JTokenType.Object or JTokenType.Array => value.ToString(Formatting.None),
				_ => value.ToString(Formatting.None).Trim('"'),
			};
		}
		return map;
	}

	public override void WriteJson(JsonWriter writer, Dictionary<string, string>? value, JsonSerializer serializer)
	{
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		writer.WriteStartObject();
		foreach (var pair in value)
		{
			writer.WritePropertyName(pair.Key);
			FlexibleStringConverter.Write(writer, pair.Value);
		}
		writer.WriteEndObject();
	}
}
