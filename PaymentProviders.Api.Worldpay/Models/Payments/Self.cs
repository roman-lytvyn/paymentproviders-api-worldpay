using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Self
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
