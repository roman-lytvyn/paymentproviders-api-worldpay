using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsPartialCancelRequest
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("value")]
    public Value? Value { get; set; }
}
