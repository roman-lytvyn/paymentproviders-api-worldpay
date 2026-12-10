namespace PaymentProviders.Api.Worldpay.IntegrationTests;

public class PaymentTests : TestsBase
{
	[Test]
	public async Task Payment_IsAuthorizedQueriedAndCancelled()
	{
		var payment = await AuthorizeAsync();

		var events = Ok(await Api.Payments.QueryAsync(LinkData(payment.Links!.Self!.Href)));
		Assert.That(events.LastEvent, Is.Not.Empty);

		Ok(await Api.Payments.CancelAsync(LinkData(payment.Actions!.CancelPayment!.Href)));
	}

	[Test]
	public async Task Payment_IsSettled()
	{
		var payment = await AuthorizeAsync();

		Ok(await Api.Payments.SettleAsync(LinkData(payment.Actions!.SettlePayment!.Href)));
	}

	[Test]
	public async Task Payment_IsPartiallySettled()
	{
		var payment = await AuthorizeAsync(300);

		Ok(await Api.Payments.PartialSettleAsync(LinkData(payment.Actions!.PartiallySettlePayment!.Href), new PaymentsPartialSettleRequest
		{
			Value = new Value { Currency = "GBP", Amount = 100 }
		}));
	}

	[Test]
	public async Task Payment_IsPartiallyCancelled()
	{
		var payment = await AuthorizeAsync(300);

		Ok(await Api.Payments.PartialCancelAsync(LinkData(payment.Actions!.PartiallyCancelPayment!.Href), new PaymentsPartialCancelRequest
		{
			Value = new Value { Currency = "GBP", Amount = 100 }
		}));
	}

	[Test]
	public async Task Payment_IsReversed()
	{
		var payment = await AuthorizeAsync();

		Ok(await Api.Payments.ReverseAsync(LinkData(payment.Actions!.ReversePayment!.Href)));
	}

	[Test]
	public async Task UnknownPayment_IsRefused() => Refused(await Api.Payments.QueryAsync("unknown"));
}