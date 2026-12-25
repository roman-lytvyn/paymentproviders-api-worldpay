using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsInstruction
{
    [JsonProperty("method")]
    public string? Method { get; set; }

    [JsonProperty("paymentInstrument")]
    public PaymentsInstructionPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("narrative")]
    public Narrative? Narrative { get; set; }

    [JsonProperty("tokenCreation")]
    public TokenCreation? TokenCreation { get; set; }

    [JsonProperty("value")]
    public InstructionValue? Value { get; set; }

    [JsonProperty("debtRepayment")]
    public bool? DebtRepayment { get; set; }

    [JsonProperty("fraud")]
    public PaymentsFraud? Fraud { get; set; }

    [JsonProperty("threeDS")]
    public PaymentsThreeDS? ThreeDS { get; set; }

    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("shipping")]
    public Shipping? Shipping { get; set; }

    [JsonProperty("exemption")]
    public Exemption? Exemption { get; set; }

    [JsonProperty("settlement")]
    public Settlement? Settlement { get; set; }

    [JsonProperty("customerAgreement")]
    public PaymentsCustomerAgreement? CustomerAgreement { get; set; }

    [JsonProperty("recipient")]
    public PaymentsRecipient? Recipient { get; set; }

    [JsonProperty("consumerBillPayment")]
    public bool? ConsumerBillPayment { get; set; }

    [JsonProperty("fundsTransfer")]
    public PaymentsFundsTransfer? FundsTransfer { get; set; }

    [JsonProperty("requestAccountUpdater")]
    public bool? RequestAccountUpdater { get; set; }
}
