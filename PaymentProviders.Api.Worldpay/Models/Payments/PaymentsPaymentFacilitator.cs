using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsPaymentFacilitator
{
    [JsonProperty("schemeId")]
    public string? SchemeId { get; set; }

    [JsonProperty("independentSalesOrganizationId")]
    public string? IndependentSalesOrganizationId { get; set; }

    [JsonProperty("subMerchant")]
    public PaymentsSubMerchant? SubMerchant { get; set; }
}
