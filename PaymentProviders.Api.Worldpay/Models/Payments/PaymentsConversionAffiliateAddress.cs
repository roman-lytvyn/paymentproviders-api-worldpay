using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsConversionAffiliateAddress
{
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }
}
