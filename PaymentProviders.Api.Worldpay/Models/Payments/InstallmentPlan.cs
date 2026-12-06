using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class InstallmentPlan
{
    [JsonProperty("numberOfInstallments")]
    public long? NumberOfInstallments { get; set; }
}
