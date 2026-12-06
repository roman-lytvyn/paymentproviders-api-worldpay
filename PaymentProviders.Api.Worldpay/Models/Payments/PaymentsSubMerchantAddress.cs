using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsSubMerchantAddress
{
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("street")]
    public string? Street { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }
}
