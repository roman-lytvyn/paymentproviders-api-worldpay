namespace PaymentProviders.Api.Worldpay.Models;

public static class FraudOutcome
{
    public const string LowRisk = "lowRisk";

    public const string HighRisk = "highRisk";

    public const string Review = "review";

    public const string LowRiskSilentMode = "lowRisk(silentMode)";

    public const string HighRiskSilentMode = "highRisk(silentMode)";

    public const string ReviewSilentMode = "review(silentMode)";
}
