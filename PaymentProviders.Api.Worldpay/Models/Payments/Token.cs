using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Token
{
    [JsonProperty("href")]
    public string? Href { get; set; }

    [JsonProperty("tokenId")]
    public string? TokenId { get; set; }

    [JsonProperty("tokenExpiryDateTime")]
    public string? TokenExpiryDateTime { get; set; }

    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    [JsonProperty("tokenNumber")]
    public string? TokenNumber { get; set; }

    [JsonProperty("cardHolderName")]
    public string? CardHolderName { get; set; }

    [JsonProperty("cardExpiry")]
    public ExpiryDate? CardExpiry { get; set; }

    [JsonProperty("bin")]
    public string? Bin { get; set; }

    [JsonProperty("fundingType")]
    public string? FundingType { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("schemeReference")]
    public string? SchemeReference { get; set; }

    [JsonProperty("conflicts")]
    public TokenResponseConflicts? Conflicts { get; set; }

    [JsonProperty("networkType")]
    public string? NetworkType { get; set; }

    [JsonProperty("last4Digits")]
    public string? Last4Digits { get; set; }
}
