namespace PaymentProviders.Api.Worldpay;

/// <summary>The error Worldpay returned.</summary>
public class WorldpayError
{
	/// <summary>Name of the error.</summary>
	public string? ErrorName { get; set; }

	/// <summary>What went wrong.</summary>
	public string? Message { get; set; }

	/// <summary>Path of the request field the error is about.</summary>
	public string? JsonPath { get; set; }

	/// <summary>The request header the error is about.</summary>
	public string? HeaderName { get; set; }

	/// <summary>The errors found in individual fields.</summary>
	public List<WorldpayError>? ValidationErrors { get; set; }

	public override string ToString() => string.Join(" ",
		new[] { ErrorName, JsonPath ?? HeaderName, Message }.Where(text => !string.IsNullOrEmpty(text)));
}
