using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class DeviceDataResponse201Authentication
{
    [JsonProperty("version")]
    public string? Version { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("authenticationValue")]
    public string? AuthenticationValue { get; set; }

    [JsonProperty("eci")]
    public string? Eci { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("cryptogramAlgorithm")]
    public string? CryptogramAlgorithm { get; set; }

    [JsonProperty("challengePreference")]
    public string? ChallengePreference { get; set; }

    [JsonProperty("authenticationFlow")]
    public string? AuthenticationFlow { get; set; }

    [JsonProperty("networkScore")]
    public string? NetworkScore { get; set; }

    [JsonProperty("brand")]
    public string? Brand { get; set; }
}
