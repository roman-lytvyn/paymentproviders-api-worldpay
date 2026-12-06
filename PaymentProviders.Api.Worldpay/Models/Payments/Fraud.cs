using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Fraud
{
    /// <seealso cref="FraudOutcome"/>
    [JsonProperty("outcome")]
    public string? Outcome { get; set; }

    [JsonProperty("score")]
    public decimal? Score { get; set; }
}
