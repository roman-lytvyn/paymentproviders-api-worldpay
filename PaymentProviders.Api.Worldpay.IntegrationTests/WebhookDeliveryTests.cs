using PaymentProviders.Api.Worldpay.Webhooks;

namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>
/// Real webhooks Worldpay sends for what the tests do. Worldpay is given the webhook address by its Implementation
/// Manager, not through the API, so the address of the account has to point at a channel of the webhook inbox, see
/// <see cref="WebhookInbox"/>, named by <c>WORLDPAY_WEBHOOK_CHANNEL</c>. Each test waits for the delivery and, when
/// <c>WORLDPAY_WEBHOOK_SECRET</c> is set, checks its signature. Skipped when no inbox or channel is configured.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(2);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Connect()
	{
		if (!WebhookInbox.IsConfigured || WorldpayTestConfig.WebhookChannel == null)
			Assert.Ignore("Set WEBHOOK_INBOX_URL, WEBHOOK_INBOX_TOKEN and WORLDPAY_WEBHOOK_CHANNEL to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectToChannelAsync(WorldpayTestConfig.WebhookChannel!);
	}

	[TearDown]
	public async Task Disconnect()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task AuthorizedPayment_SendsAuthorized()
	{
		var reference = Unique("hook");
		await AuthorizeAsync(reference: reference);

		await AssertDeliveredAsync(WorldpayWebhookEventTypes.Authorized, reference);
	}

	[Test]
	public async Task CancelledPayment_SendsCancelled()
	{
		var reference = Unique("hook");
		var payment = await AuthorizeAsync(reference: reference);
		Ok(await Api.Payments.CancelAsync(LinkData(payment.Actions!.CancelPayment!.Href)));

		await AssertDeliveredAsync(WorldpayWebhookEventTypes.Cancelled, reference);
	}

	private async Task AssertDeliveredAsync(string type, string reference)
	{
		var delivery = await _inbox.WaitForAsync(candidate => Find(candidate.Text, type, reference) != null, Delivery, $"{type} of {reference}");

		if (WorldpayTestConfig.WebhookSecret != null)
		{
			var verifier = new WorldpayWebhookVerifier(WorldpayTestConfig.WebhookSecret);
			Assert.That(verifier.Verify(delivery.Header("Event-Signature"), delivery.Text), Is.True, "The signature of the delivery does not match.");
		}
	}

	private static WebhookEvent? Find(string body, string type, string reference)
	{
		try
		{
			var webhookEvent = WorldpayWebhookVerifier.Parse(body);
			return webhookEvent.Type == type && webhookEvent.TransactionReference == reference ? webhookEvent : null;
		}
		catch (Exception ex) when (ex is Newtonsoft.Json.JsonException or ArgumentException)
		{
			return null;
		}
	}
}