namespace PaymentProviders.Api.Worldpay.Models;

public static class PaymentsThreeDSChallengePreference
{
    public const string NoPreference = "noPreference";

    public const string NoChallengeRequested = "noChallengeRequested";

    public const string ChallengeRequested = "challengeRequested";

    public const string ChallengeMandated = "challengeMandated";

    public const string NoChallengeRequestedTRAPerformed = "noChallengeRequestedTRAPerformed";
}
