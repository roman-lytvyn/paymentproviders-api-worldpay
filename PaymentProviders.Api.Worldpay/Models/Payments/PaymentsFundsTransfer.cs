using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsFundsTransfer
{
    /// <seealso cref="PaymentsFundsTransferType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <seealso cref="PaymentsFundsTransferPurpose"/>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }

    [JsonProperty("recipient")]
    public PaymentsFundsRecipient? Recipient { get; set; }

    [JsonProperty("sender")]
    public PaymentsFundsSender? Sender { get; set; }
}
