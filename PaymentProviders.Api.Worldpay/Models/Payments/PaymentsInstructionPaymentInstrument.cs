using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsInstructionPaymentInstrument
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    [JsonProperty("cardHolderName")]
    public string? CardHolderName { get; set; }

    [JsonProperty("expiryDate")]
    public ExpiryDate? ExpiryDate { get; set; }

    [JsonProperty("cvc")]
    public string? Cvc { get; set; }

    [JsonProperty("billingAddress")]
    public PaymentsBillingAddress? BillingAddress { get; set; }

    [JsonProperty("routing")]
    public Routing? Routing { get; set; }

    [JsonProperty("tokenId")]
    public string? TokenId { get; set; }

    [JsonProperty("href")]
    public string? Href { get; set; }

    [JsonProperty("namespace")]
    public string? Namespace { get; set; }

    [JsonProperty("cvcSessionHref")]
    public string? CvcSessionHref { get; set; }

    [JsonProperty("sessionHref")]
    public string? SessionHref { get; set; }

    [JsonProperty("tokenNumber")]
    public string? TokenNumber { get; set; }

    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    [JsonProperty("eci")]
    public string? Eci { get; set; }

    [JsonProperty("fpanLastFour")]
    public string? FpanLastFour { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("walletToken")]
    public string? WalletToken { get; set; }
}
