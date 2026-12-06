using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsCustomerAgreement
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <seealso cref="PaymentsCustomerAgreementStoredCardUsage"/>
    [JsonProperty("storedCardUsage")]
    public string? StoredCardUsage { get; set; }

    /// <seealso cref="PaymentsCustomerAgreementInstallmentType"/>
    [JsonProperty("installmentType")]
    public string? InstallmentType { get; set; }

    [JsonProperty("installmentPlan")]
    public InstallmentPlan? InstallmentPlan { get; set; }

    [JsonProperty("schemeReference")]
    public string? SchemeReference { get; set; }

    [JsonProperty("schemeSupplementaryReference")]
    public string? SchemeSupplementaryReference { get; set; }
}
