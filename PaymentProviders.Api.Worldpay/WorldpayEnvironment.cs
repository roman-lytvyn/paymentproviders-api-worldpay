namespace PaymentProviders.Api.Worldpay;

/// <summary>The Worldpay environment a client talks to.</summary>
public enum WorldpayEnvironment
{
	/// <summary>The test environment, <c>try.access.worldpay.com</c>.</summary>
	Test,

	/// <summary>The live environment, <c>access.worldpay.com</c>. Calls move real money.</summary>
	Live
}
