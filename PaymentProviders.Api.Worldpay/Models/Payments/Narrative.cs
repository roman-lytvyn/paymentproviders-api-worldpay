using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Narrative
{
    [JsonProperty("line1")]
    public string? Line1 { get; set; }

    [JsonProperty("line2")]
    public string? Line2 { get; set; }
}
