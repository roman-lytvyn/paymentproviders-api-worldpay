using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class TokenConflictPaymentInstrument
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    [JsonProperty("cardHolderName")]
    public string? CardHolderName { get; set; }

    [JsonProperty("cardExpiryDate")]
    public ExpiryDate? CardExpiryDate { get; set; }

    [JsonProperty("billingAddress")]
    public PaymentsBillingAddress? BillingAddress { get; set; }
}
