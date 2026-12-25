using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class ReversalResponse
{
    [JsonProperty("outcome")]
    public string? Outcome { get; set; }

    [JsonProperty("_links")]
    public PaymentsLink? Links { get; set; }
}
