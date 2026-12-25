using System.Net;

namespace PaymentProviders.Api.Worldpay.UnitTests;

public class ResponseTests
{
	[Test]
	public async Task ErrorBodyIsParsed()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest,
			"{\"errorName\":\"bodyDoesNotMatchSchema\",\"message\":\"The json body provided does not match the expected schema\",\"validationErrors\":[{\"errorName\":\"fieldIsMissing\",\"jsonPath\":\"$.instruction\",\"message\":\"Field is missing\"}]}"));

		var response = await stub.Client().Payments.QueryAsync("abc");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
		Assert.That(response.Error!.ErrorName, Is.EqualTo("bodyDoesNotMatchSchema"));
		Assert.That(response.Error.ValidationErrors![0].JsonPath, Is.EqualTo("$.instruction"));
	}

	[Test]
	public async Task UnreadableErrorBodyIsKeptAsText()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent("gateway down") });

		var response = await stub.Client().Payments.QueryAsync("abc");

		Assert.That(response.Error!.Message, Is.EqualTo("gateway down"));
	}

	[Test]
	public async Task CorrelationIdIsReturned()
	{
		var stub = new StubHandler(_ =>
		{
			var answer = StubHandler.Json(HttpStatusCode.OK, "{}");
			answer.Headers.Add("WP-CorrelationId", "corr-1");
			return answer;
		});

		var response = await stub.Client().Payments.QueryAsync("abc");

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.CorrelationId, Is.EqualTo("corr-1"));
	}
}
