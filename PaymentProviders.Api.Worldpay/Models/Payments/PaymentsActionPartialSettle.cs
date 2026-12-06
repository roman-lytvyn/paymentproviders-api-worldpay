using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsActionPartialSettle
{
    [JsonProperty("href")]
    public string? Href { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }
}
