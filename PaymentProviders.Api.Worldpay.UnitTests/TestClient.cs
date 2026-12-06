namespace PaymentProviders.Api.Worldpay.UnitTests;

public static class TestClient
{
	public static WorldpayApiClient Client(this StubHandler stub) =>
		new(new WorldpayApiSettings { Username = "test-user", Password = "test-secret" }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Is.EqualTo("Basic dGVzdC11c2VyOnRlc3Qtc2VjcmV0"));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("try.access.worldpay.com"));
		Assert.That(request.Headers.GetValues("WP-Api-Version").Single(), Is.EqualTo("2024-06-01"));
	}
}
