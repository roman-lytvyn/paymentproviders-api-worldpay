using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class IncreaseAuthorizationAmounts
{
    [JsonProperty("totalAuthorized")]
    public long? TotalAuthorized { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
