using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsResponse201Actions
{
    [JsonProperty("cancelPayment")]
    public PaymentsActionCancel? CancelPayment { get; set; }

    [JsonProperty("partiallyCancelPayment")]
    public PaymentsActionPartialCancel? PartiallyCancelPayment { get; set; }

    [JsonProperty("settlePayment")]
    public PaymentsActionSettle? SettlePayment { get; set; }

    [JsonProperty("partiallySettlePayment")]
    public PaymentsActionPartialSettle? PartiallySettlePayment { get; set; }

    [JsonProperty("increaseAuthorizedAmount")]
    public PaymentsActionIncreaseAuthorizedAmount? IncreaseAuthorizedAmount { get; set; }

    [JsonProperty("reversePayment")]
    public PaymentsActionReverse? ReversePayment { get; set; }

    [JsonProperty("supply3dsDeviceData")]
    public PaymentsActionSupply3dsDeviceData? Supply3dsDeviceData { get; set; }
}
