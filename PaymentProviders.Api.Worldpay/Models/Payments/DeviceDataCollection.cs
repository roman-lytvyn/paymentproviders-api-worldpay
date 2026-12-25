using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class DeviceDataCollection
{
    [JsonProperty("jwt")]
    public string? Jwt { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("bin")]
    public string? Bin { get; set; }
}
