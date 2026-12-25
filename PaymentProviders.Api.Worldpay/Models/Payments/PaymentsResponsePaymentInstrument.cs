using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsResponsePaymentInstrument
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("cardBin")]
    public string? CardBin { get; set; }

    [JsonProperty("lastFour")]
    public string? LastFour { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("expiryDate")]
    public ExpiryDate? ExpiryDate { get; set; }

    /// <seealso cref="PaymentsResponsePaymentInstrumentCardBrand"/>
    [JsonProperty("cardBrand")]
    public string? CardBrand { get; set; }

    /// <seealso cref="PaymentsResponsePaymentInstrumentFundingType"/>
    [JsonProperty("fundingType")]
    public string? FundingType { get; set; }

    /// <seealso cref="PaymentsResponsePaymentInstrumentCategory"/>
    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("issuerName")]
    public string? IssuerName { get; set; }

    [JsonProperty("paymentAccountReference")]
    public string? PaymentAccountReference { get; set; }
}
