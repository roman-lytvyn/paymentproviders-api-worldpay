namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>Endpoints no test can call successfully with the test credentials, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Needs a settled payment: the test environment settles a payment later, not within a test run.",
			"POST /api/payments/{linkData}/refunds", "POST /api/payments/{linkData}/partialRefunds");

		Add(reasons, "Needs a payment that waits for 3DS device data or a challenge, which a plain test card never triggers.",
			"POST /api/payments/{linkData}/3dsDeviceData", "POST /api/payments/{linkData}/3dsChallenges");

		Add(reasons, "Worldpay enables incremental authorizations per merchant account, and only for some merchant categories.",
			"POST /api/payments/{linkData}/incrementalAuthorizations");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}