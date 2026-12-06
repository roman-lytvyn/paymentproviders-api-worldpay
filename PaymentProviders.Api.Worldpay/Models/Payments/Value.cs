using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Value
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
