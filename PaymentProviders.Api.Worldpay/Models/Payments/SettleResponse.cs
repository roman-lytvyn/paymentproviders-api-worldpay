using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class SettleResponse
{
    [JsonProperty("outcome")]
    public string? Outcome { get; set; }

    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }

    [JsonProperty("_links")]
    public PaymentsLink? Links { get; set; }

    [JsonProperty("_actions")]
    public SettleActionList? Actions { get; set; }
}
