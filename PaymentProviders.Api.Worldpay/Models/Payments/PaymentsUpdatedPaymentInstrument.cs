using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsUpdatedPaymentInstrument
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("appliedNetworkToken")]
    public bool? AppliedNetworkToken { get; set; }

    [JsonProperty("cardBin")]
    public string? CardBin { get; set; }

    [JsonProperty("lastFour")]
    public string? LastFour { get; set; }

    /// <seealso cref="PaymentsUpdatedPaymentInstrumentAccountUpdaterMessage"/>
    [JsonProperty("accountUpdaterMessage")]
    public string? AccountUpdaterMessage { get; set; }

    [JsonProperty("expiryDate")]
    public ExpiryDate? ExpiryDate { get; set; }

    [JsonProperty("cardBrand")]
    public string? CardBrand { get; set; }

    [JsonProperty("fundingType")]
    public string? FundingType { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }
}
