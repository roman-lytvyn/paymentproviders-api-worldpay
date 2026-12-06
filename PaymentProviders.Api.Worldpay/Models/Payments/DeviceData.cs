using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class DeviceData
{
    [JsonProperty("acceptHeader")]
    public string? AcceptHeader { get; set; }

    [JsonProperty("userAgentHeader")]
    public string? UserAgentHeader { get; set; }

    [JsonProperty("browserLanguage")]
    public string? BrowserLanguage { get; set; }

    [JsonProperty("browserJavaEnabled")]
    public bool? BrowserJavaEnabled { get; set; }

    [JsonProperty("browserColorDepth")]
    public string? BrowserColorDepth { get; set; }

    [JsonProperty("browserScreenHeight")]
    public long? BrowserScreenHeight { get; set; }

    [JsonProperty("browserScreenWidth")]
    public long? BrowserScreenWidth { get; set; }

    [JsonProperty("timeZone")]
    public string? TimeZone { get; set; }

    [JsonProperty("browserJavascriptEnabled")]
    public bool? BrowserJavascriptEnabled { get; set; }

    /// <seealso cref="DeviceDataChannel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }
}
