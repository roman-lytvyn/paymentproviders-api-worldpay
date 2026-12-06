using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Settlement
{
    [JsonProperty("auto")]
    public bool? Auto { get; set; }

    [JsonProperty("cancelOn")]
    public Cancellation? CancelOn { get; set; }
}
