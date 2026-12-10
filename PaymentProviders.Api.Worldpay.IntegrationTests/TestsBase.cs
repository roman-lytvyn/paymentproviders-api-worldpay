namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Worldpay test environment with test credentials, so nothing is charged.
/// They are skipped (not failed) when no credentials are configured, see <see cref="WorldpayTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static WorldpayApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static WorldpayApiClient Api
	{
		get
		{
			if (!WorldpayTestConfig.IsComplete)
				Assert.Ignore("Set WORLDPAY_USERNAME, WORLDPAY_PASSWORD and WORLDPAY_ENTITY (or WORLDPAY_KEY_FILE) to run the integration tests.");

			return _client ??= new WorldpayApiClient(new WorldpayApiSettings
			{
				Username = WorldpayTestConfig.Username!,
				Password = WorldpayTestConfig.Password!,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Worldpay accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(WorldpayResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Worldpay refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(WorldpayResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(WorldpayResponse response) =>
		$"{(int)response.StatusCode}: {response.Error} (correlation {response.CorrelationId})";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>The part of an action link the follow-up calls take: its last path segment.</summary>
	protected static string LinkData(string? href) => href!.TrimEnd('/').Split('/').Last();

	/// <summary>Authorizes a payment of the given amount with the test card and returns the answer.</summary>
	protected static async Task<PaymentsResponse201> AuthorizeAsync(long amount = 250, string? reference = null)
	{
		var payment = Ok(await Api.Payments.CreateAsync(new PaymentRequest
		{
			TransactionReference = reference ?? Unique("order"),
			Merchant = new Merchant { Entity = WorldpayTestConfig.Entity },
			Instruction = new PaymentsInstruction
			{
				Method = "card",
				PaymentInstrument = new PaymentsInstructionPaymentInstrument
				{
					Type = "plain",
					CardNumber = "4444333322221111",
					CardHolderName = "Jane Doe",
					ExpiryDate = new ExpiryDate { Month = 5, Year = 2035 }
				},
				Value = new InstructionValue { Currency = "GBP", Amount = amount }
			}
		}));
		Assert.That(payment.Outcome, Is.EqualTo("authorized"));
		return payment;
	}
}