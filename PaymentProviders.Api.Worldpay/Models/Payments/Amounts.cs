using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Amounts
{
    [JsonProperty("requested")]
    public long? Requested { get; set; }

    [JsonProperty("totalAuthorized")]
    public long? TotalAuthorized { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("partialAuthorization")]
    public bool? PartialAuthorization { get; set; }
}
