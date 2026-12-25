using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsExemptionRequest
{
    /// <seealso cref="PaymentsExemptionRequestPlacement"/>
    [JsonProperty("placement")]
    public string? Placement { get; set; }

    /// <seealso cref="PaymentsExemptionRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
