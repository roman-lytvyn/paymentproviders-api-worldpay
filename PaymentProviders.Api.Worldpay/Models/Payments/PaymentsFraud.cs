using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsFraud
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("silentMode")]
    public bool? SilentMode { get; set; }

    [Obsolete("Deprecated by Worldpay.")]
    [JsonProperty("tmxSessionId")]
    public string? TmxSessionId { get; set; }

    [JsonProperty("custom")]
    public Custom? Custom { get; set; }

    [JsonProperty("deviceData")]
    public PaymentsFraudDeviceData? DeviceData { get; set; }
}
