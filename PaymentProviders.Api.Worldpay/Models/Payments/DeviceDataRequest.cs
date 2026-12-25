using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class DeviceDataRequest
{
    [JsonProperty("collectionReference")]
    public string? CollectionReference { get; set; }
}
