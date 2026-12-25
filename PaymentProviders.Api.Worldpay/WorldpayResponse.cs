using System.Net;

namespace PaymentProviders.Api.Worldpay;

/// <summary>The outcome of one Worldpay call. API errors are returned here, not thrown.</summary>
public partial class WorldpayResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Worldpay returned, when the call failed.</summary>
	public WorldpayError? Error { get; set; }

	/// <summary>The <c>WP-CorrelationId</c> of the answer, to quote when asking Worldpay about a call.</summary>
	public string? CorrelationId { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
