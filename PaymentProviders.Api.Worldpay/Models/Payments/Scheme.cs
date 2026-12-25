using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Scheme
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("supplementaryReference")]
    public string? SupplementaryReference { get; set; }
}
