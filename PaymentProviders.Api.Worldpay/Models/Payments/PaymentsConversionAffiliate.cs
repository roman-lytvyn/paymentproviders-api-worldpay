using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsConversionAffiliate
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("address")]
    public PaymentsConversionAffiliateAddress? Address { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("taxReference")]
    public string? TaxReference { get; set; }
}
