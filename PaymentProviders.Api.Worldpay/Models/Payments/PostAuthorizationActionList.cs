using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PostAuthorizationActionList
{
    [JsonProperty("refundPayment")]
    public PaymentsActionRefund? RefundPayment { get; set; }

    [JsonProperty("partiallyRefundPayment")]
    public PaymentsActionPartialRefund? PartiallyRefundPayment { get; set; }

    [JsonProperty("partiallySettlePayment")]
    public PaymentsActionPartialSettle? PartiallySettlePayment { get; set; }

    [JsonProperty("cancelPayment")]
    public PaymentsActionCancel? CancelPayment { get; set; }

    [JsonProperty("partiallyCancelPayment")]
    public PaymentsActionPartialCancel? PartiallyCancelPayment { get; set; }

    [JsonProperty("reversePayment")]
    public PaymentsActionReverse? ReversePayment { get; set; }
}
