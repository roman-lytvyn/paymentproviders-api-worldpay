using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class ExpiryDate
{
    [JsonProperty("year")]
    public long? Year { get; set; }

    [JsonProperty("month")]
    public long? Month { get; set; }
}
