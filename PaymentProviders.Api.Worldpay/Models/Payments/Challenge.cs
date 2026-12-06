using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Challenge
{
    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    /// <seealso cref="ChallengeWindowSize"/>
    [JsonProperty("windowSize")]
    public string? WindowSize { get; set; }

    /// <seealso cref="ChallengePreference"/>
    [JsonProperty("preference")]
    public string? Preference { get; set; }
}
