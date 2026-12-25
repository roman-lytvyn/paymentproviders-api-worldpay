using Newtonsoft.Json;
using NUnit.Framework;
using PaymentProviders.Api.Worldpay.Transport;

namespace PaymentProviders.Api.Worldpay.UnitTests;

public class FreeFormConvertersTests
{
	private sealed class Holder
	{
		[JsonProperty("fields")]
		[JsonConverter(typeof(FreeFormMapConverter))]
		public Dictionary<string, string>? Fields { get; set; }

		[JsonProperty("value")]
		[JsonConverter(typeof(FlexibleStringConverter))]
		public string? Value { get; set; }

		[JsonProperty("values", ItemConverterType = typeof(FlexibleStringConverter))]
		public List<string>? Values { get; set; }
	}

	[Test]
	public void ReadsAnyJsonValueAsText()
	{
		var holder = JsonConvert.DeserializeObject<Holder>(
			"{\"fields\":{\"a\":\"x\",\"b\":5,\"c\":true,\"d\":{\"k\":1},\"e\":null},\"value\":12.5,\"values\":[\"s\",3,{\"k\":[1]}]}")!;

		Assert.That(holder.Fields!["a"], Is.EqualTo("x"));
		Assert.That(holder.Fields["b"], Is.EqualTo("5"));
		Assert.That(holder.Fields["c"], Is.EqualTo("true"));
		Assert.That(holder.Fields["d"], Is.EqualTo("{\"k\":1}"));
		Assert.That(holder.Fields["e"], Is.Null);
		Assert.That(holder.Value, Is.EqualTo("12.5"));
		Assert.That(holder.Values, Is.EqualTo(new[] { "s", "3", "{\"k\":[1]}" }));
	}

	[Test]
	public void WritesJsonTextBackAsJson()
	{
		var json = JsonConvert.SerializeObject(new Holder
		{
			Fields = new Dictionary<string, string> { ["a"] = "x", ["d"] = "{\"k\":1}" },
			Value = "[1,2]",
			Values = new List<string> { "plain", "{\"k\":2}" }
		});

		Assert.That(json, Is.EqualTo("{\"fields\":{\"a\":\"x\",\"d\":{\"k\":1}},\"value\":[1,2],\"values\":[\"plain\",{\"k\":2}]}"));
	}

	[Test]
	public void ReadsNullAsNull()
	{
		var holder = JsonConvert.DeserializeObject<Holder>("{\"fields\":null,\"value\":null,\"values\":null}")!;

		Assert.That(holder.Fields, Is.Null);
		Assert.That(holder.Value, Is.Null);
		Assert.That(holder.Values, Is.Null);
	}
}
