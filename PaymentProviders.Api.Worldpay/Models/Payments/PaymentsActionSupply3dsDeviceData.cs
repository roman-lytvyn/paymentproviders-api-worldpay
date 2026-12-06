using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsActionSupply3dsDeviceData
{
    [JsonProperty("href")]
    public string? Href { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }
}
