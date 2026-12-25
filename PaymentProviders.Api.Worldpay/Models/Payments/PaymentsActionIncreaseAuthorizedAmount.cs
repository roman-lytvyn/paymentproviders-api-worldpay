using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsActionIncreaseAuthorizedAmount
{
    [JsonProperty("href")]
    public string? Href { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }
}
