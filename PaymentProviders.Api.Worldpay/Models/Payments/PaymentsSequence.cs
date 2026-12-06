using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsSequence
{
    [JsonProperty("number")]
    public long? Number { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }
}
