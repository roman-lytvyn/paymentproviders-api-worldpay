using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsIncreaseAuthorizedAmountRequest
{
    [JsonProperty("value")]
    public Value? Value { get; set; }
}
