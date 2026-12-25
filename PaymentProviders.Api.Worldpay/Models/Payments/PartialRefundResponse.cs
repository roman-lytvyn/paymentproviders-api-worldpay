using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PartialRefundResponse
{
    [JsonProperty("outcome")]
    public string? Outcome { get; set; }

    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }

    [JsonProperty("_links")]
    public PaymentsLink? Links { get; set; }

    [JsonProperty("_actions")]
    public PartialRefundActionList? Actions { get; set; }
}
