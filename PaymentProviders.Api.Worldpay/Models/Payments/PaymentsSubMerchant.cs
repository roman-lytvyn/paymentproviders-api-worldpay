using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsSubMerchant
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("address")]
    public PaymentsSubMerchantAddress? Address { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("taxReference")]
    public string? TaxReference { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }
}
