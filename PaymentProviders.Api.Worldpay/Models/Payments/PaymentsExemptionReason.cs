namespace PaymentProviders.Api.Worldpay.Models;

public static class PaymentsExemptionReason
{
    public const string IssuerHonored = "issuerHonored";

    public const string MerchantInitiatedTransaction = "merchantInitiatedTransaction";

    public const string OneLegOut = "oneLegOut";

    public const string Moto = "moto";

    public const string Contactless = "contactless";

    public const string IssuerRejected = "issuerRejected";

    public const string HighRisk = "highRisk";

    public const string Invalid = "invalid";

    public const string UnsupportedScheme = "unsupportedScheme";

    public const string UnsupportedAcquirer = "unsupportedAcquirer";

    public const string Unknown = "unknown";
}
