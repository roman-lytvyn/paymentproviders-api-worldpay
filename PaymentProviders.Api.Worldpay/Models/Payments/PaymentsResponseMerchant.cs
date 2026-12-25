using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsResponseMerchant
{
    [JsonProperty("downstreamIdentity")]
    public string? DownstreamIdentity { get; set; }
}
