namespace PaymentProviders.Api.Worldpay;

/// <summary>Headers of a single call.</summary>
public class WorldpayRequestOptions
{
	/// <summary><c>WP-Api-Version</c> for this call only; the version of the settings when not set.</summary>
	public string? ApiVersion { get; set; }
}
