using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Advice
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
