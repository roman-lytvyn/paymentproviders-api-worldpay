using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentRequest
{
    [JsonProperty("transactionReference")]
    public string? TransactionReference { get; set; }

    [JsonProperty("orderReference")]
    public string? OrderReference { get; set; }

    [JsonProperty("merchant")]
    public Merchant? Merchant { get; set; }

    [JsonProperty("instruction")]
    public PaymentsInstruction? Instruction { get; set; }

    /// <seealso cref="PaymentRequestChannel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }
}
