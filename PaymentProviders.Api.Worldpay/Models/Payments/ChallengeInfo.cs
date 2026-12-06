using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class ChallengeInfo
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("jwt")]
    public string? Jwt { get; set; }

    [JsonProperty("payload")]
    public string? Payload { get; set; }
}
