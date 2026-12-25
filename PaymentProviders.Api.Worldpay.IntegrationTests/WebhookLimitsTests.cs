namespace PaymentProviders.Api.Worldpay.IntegrationTests;

public class WebhookLimitsTests
{
	[Test]
	public void EveryEventTypeOfTheLibraryIsDeliveredOrHasAReason()
	{
		var covered = WebhookLimits.Delivered.Concat(WebhookLimits.Reasons.Keys);
		Assert.That(WebhookLimits.LibraryTypes().Where(type => !covered.Contains(type)), Is.Empty);
	}

	[Test]
	public void NoEventTypeIsBothDeliveredAndLimited()
	{
		Assert.That(WebhookLimits.Delivered.Where(WebhookLimits.Reasons.ContainsKey), Is.Empty);
	}
}