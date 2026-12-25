using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class QueryActionList
{
    [JsonProperty("settlePayment")]
    public PaymentsActionSettle? SettlePayment { get; set; }

    [JsonProperty("partiallySettlePayment")]
    public PaymentsActionPartialSettle? PartiallySettlePayment { get; set; }

    [JsonProperty("refundPayment")]
    public PaymentsActionRefund? RefundPayment { get; set; }

    [JsonProperty("partiallyRefundPayment")]
    public PaymentsActionPartialRefund? PartiallyRefundPayment { get; set; }

    [JsonProperty("cancelPayment")]
    public PaymentsActionCancel? CancelPayment { get; set; }

    [JsonProperty("partiallyCancelPayment")]
    public PaymentsActionPartialCancel? PartiallyCancelPayment { get; set; }

    [JsonProperty("increaseAuthorizedAmount")]
    public PaymentsActionIncreaseAuthorizedAmount? IncreaseAuthorizedAmount { get; set; }

    [JsonProperty("reversePayment")]
    public PaymentsActionReverse? ReversePayment { get; set; }
}
