using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class ChallengeThreeDS
{
    /// <seealso cref="ChallengeThreeDSType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <seealso cref="ChallengeThreeDSOutcome"/>
    [JsonProperty("outcome")]
    public string? Outcome { get; set; }

    /// <seealso cref="ChallengeThreeDSIssuerResponse"/>
    [JsonProperty("issuerResponse")]
    public string? IssuerResponse { get; set; }

    [JsonProperty("version")]
    public string? Version { get; set; }

    [JsonProperty("eci")]
    public string? Eci { get; set; }

    [JsonProperty("acsTransactionId")]
    public string? AcsTransactionId { get; set; }

    [JsonProperty("dsTransactionId")]
    public string? DsTransactionId { get; set; }

    [JsonProperty("challengePreference")]
    public string? ChallengePreference { get; set; }
}
