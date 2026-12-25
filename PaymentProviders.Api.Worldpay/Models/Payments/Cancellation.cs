using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Cancellation
{
    /// <seealso cref="CancellationCvcNotMatched"/>
    [JsonProperty("cvcNotMatched")]
    public string? CvcNotMatched { get; set; }

    /// <seealso cref="CancellationAvsNotMatched"/>
    [JsonProperty("avsNotMatched")]
    public string? AvsNotMatched { get; set; }
}
