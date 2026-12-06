using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class InstructionValue
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("acceptPartialAmount")]
    public bool? AcceptPartialAmount { get; set; }

    [JsonProperty("estimated")]
    public bool? Estimated { get; set; }
}
