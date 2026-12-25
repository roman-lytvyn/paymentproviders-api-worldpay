namespace PaymentProviders.Api.Worldpay;

/// <summary>The outcome of a Worldpay call that answers with a body.</summary>
public class WorldpayResponse<T> : WorldpayResponse
{
	/// <summary>The parsed body of a successful call; empty when Worldpay answered without one.</summary>
	public T? Value { get; set; }
}
