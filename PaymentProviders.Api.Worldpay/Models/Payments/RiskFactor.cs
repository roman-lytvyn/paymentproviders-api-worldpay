using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class RiskFactor
{
    /// <seealso cref="RiskFactorRisk"/>
    [JsonProperty("risk")]
    public string? Risk { get; set; }

    /// <seealso cref="RiskFactorDetail"/>
    [JsonProperty("detail")]
    public string? Detail { get; set; }

    /// <seealso cref="RiskFactorType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
