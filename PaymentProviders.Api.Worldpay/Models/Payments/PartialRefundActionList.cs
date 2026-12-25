using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PartialRefundActionList
{
    [JsonProperty("partiallyRefundPayment")]
    public PaymentsActionPartialRefund? PartiallyRefundPayment { get; set; }
}
