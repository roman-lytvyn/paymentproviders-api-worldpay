using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsRampProvider
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("conversionAffiliate")]
    public PaymentsConversionAffiliate? ConversionAffiliate { get; set; }
}
