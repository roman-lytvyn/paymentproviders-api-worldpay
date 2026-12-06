using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsCancelRequest
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
