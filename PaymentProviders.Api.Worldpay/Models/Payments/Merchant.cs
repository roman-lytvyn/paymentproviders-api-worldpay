using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Merchant
{
    [JsonProperty("entity")]
    public string? Entity { get; set; }

    [JsonProperty("mcc")]
    public string? Mcc { get; set; }

    [JsonProperty("paymentFacilitator")]
    public PaymentsPaymentFacilitator? PaymentFacilitator { get; set; }

    [JsonProperty("rampProvider")]
    public PaymentsRampProvider? RampProvider { get; set; }

    [JsonProperty("downstreamIdentityInResponse")]
    public bool? DownstreamIdentityInResponse { get; set; }
}
