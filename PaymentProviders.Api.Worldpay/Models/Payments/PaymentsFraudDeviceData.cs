using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsFraudDeviceData
{
    [JsonProperty("provider")]
    public string? Provider { get; set; }

    [JsonProperty("collectionReference")]
    public string? CollectionReference { get; set; }
}
