using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class SettleActionList
{
    [JsonProperty("refundPayment")]
    public PaymentsActionRefund? RefundPayment { get; set; }

    [JsonProperty("partiallyRefundPayment")]
    public PaymentsActionPartialRefund? PartiallyRefundPayment { get; set; }

    [JsonProperty("reversePayment")]
    public PaymentsActionReverse? ReversePayment { get; set; }
}
