using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Worldpay.Models;

namespace PaymentProviders.Api.Worldpay.UnitTests;

public class RequestTests
{
	[Test]
	public async Task LiveEnvironmentUsesTheLiveAddress()
	{
		var stub = new StubHandler();
		var client = new WorldpayApiClient(
			new WorldpayApiSettings { Username = "u", Password = "p", Environment = WorldpayEnvironment.Live }, innerHandler: stub);

		await client.Payments.QueryAsync("https://access.worldpay.com/payments/events/abc");

		Assert.That(stub.Requests[0].RequestUri!.Host, Is.EqualTo("access.worldpay.com"));
	}

	[Test]
	public async Task ApiVersionOfTheCallReplacesTheDefault()
	{
		var stub = new StubHandler();

		await stub.Client().Payments.QueryAsync("abc", new WorldpayRequestOptions { ApiVersion = "2025-01-01" });

		Assert.That(stub.Requests[0].Headers.GetValues("WP-Api-Version").Single(), Is.EqualTo("2025-01-01"));
	}

	[Test]
	public void MissingCredentialsAreRejected()
	{
		Assert.Throws<ArgumentException>(() => WorldpayApiClient.Create("", "p"));
		Assert.Throws<ArgumentException>(() => WorldpayApiClient.Create("u", ""));
	}

	[Test]
	public async Task CreateSendsTheBodyAsJson()
	{
		var stub = new StubHandler();

		await stub.Client().Payments.CreateAsync(new PaymentRequest());

		Assert.That(stub.Requests[0].Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(stub.ContentTypes[0], Does.StartWith("application/json"));
		Assert.That(JToken.Parse(stub.Bodies[0]).Type, Is.EqualTo(JTokenType.Object));
	}
}
