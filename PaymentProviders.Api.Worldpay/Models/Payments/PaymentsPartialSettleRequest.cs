using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsPartialSettleRequest
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("sequence")]
    public PaymentsSequence? Sequence { get; set; }

    [JsonProperty("value")]
    public Value? Value { get; set; }
}
