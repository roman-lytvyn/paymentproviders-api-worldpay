using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class IncreaseAuthorizationResponse
{
    [JsonProperty("outcome")]
    public string? Outcome { get; set; }

    [JsonProperty("amounts")]
    public IncreaseAuthorizationAmounts? Amounts { get; set; }

    [JsonProperty("issuer")]
    public Issuer? Issuer { get; set; }

    [JsonProperty("scheme")]
    public Scheme? Scheme { get; set; }

    [JsonProperty("_links")]
    public PaymentsLink? Links { get; set; }

    [JsonProperty("refusalCode")]
    public string? RefusalCode { get; set; }

    [JsonProperty("refusalDescription")]
    public string? RefusalDescription { get; set; }
}
