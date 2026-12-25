using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Exemption
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <seealso cref="ExemptionCapability"/>
    [JsonProperty("capability")]
    public string? Capability { get; set; }

    [JsonProperty("request")]
    public PaymentsExemptionRequest? Request { get; set; }
}
