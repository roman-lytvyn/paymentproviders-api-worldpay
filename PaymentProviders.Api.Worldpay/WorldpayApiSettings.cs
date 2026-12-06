namespace PaymentProviders.Api.Worldpay;

/// <summary>Connection settings of a <see cref="WorldpayApiClient"/>.</summary>
public class WorldpayApiSettings
{
	/// <summary>Username of the API credentials Worldpay issued.</summary>
	public string Username { get; set; } = null!;

	/// <summary>Password of the same credentials.</summary>
	public string Password { get; set; } = null!;

	/// <summary>The environment to call; the test environment when not set.</summary>
	public WorldpayEnvironment Environment { get; set; } = WorldpayEnvironment.Test;

	/// <summary>Value of the <c>WP-Api-Version</c> header sent with every call.</summary>
	public string ApiVersion { get; set; } = "2024-06-01";

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
