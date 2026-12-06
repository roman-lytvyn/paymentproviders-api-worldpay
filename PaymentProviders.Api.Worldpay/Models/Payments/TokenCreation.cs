using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class TokenCreation
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("namespace")]
    public string? Namespace { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }
}
