using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsExemption
{
    [JsonProperty("granted")]
    public bool? Granted { get; set; }

    [JsonProperty("placement")]
    public string? Placement { get; set; }

    /// <seealso cref="PaymentsExemptionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <seealso cref="PaymentsExemptionResult"/>
    [JsonProperty("result")]
    public string? Result { get; set; }

    /// <seealso cref="PaymentsExemptionReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
