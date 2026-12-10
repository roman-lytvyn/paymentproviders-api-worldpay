using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Worldpay.Webhooks;

namespace PaymentProviders.Api.Worldpay.UnitTests;

public class WebhookTests
{
	private const string Secret = "shared-secret";
	private const string Body = "{\"eventId\":\"1\"}";

	private static string Sign(string body)
	{
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(Secret));
		return BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(body))).Replace("-", "").ToLowerInvariant();
	}

	[Test]
	public void ValidSignatureIsAccepted() =>
		Assert.That(new WorldpayWebhookVerifier(Secret).Verify($"1/SHA256/{Sign(Body)}", Body), Is.True);

	[Test]
	public void AnyEntryOfSeveralMayMatch() =>
		Assert.That(new WorldpayWebhookVerifier(Secret).Verify($"1/SHA256/00, 2/SHA256/{Sign(Body)}", Body), Is.True);

	[Test]
	public void ChangedBodyIsRejected() =>
		Assert.That(new WorldpayWebhookVerifier(Secret).Verify($"1/SHA256/{Sign(Body)}", Body + " "), Is.False);

	[Test]
	public void MalformedOrMissingSignatureIsRejected()
	{
		var verifier = new WorldpayWebhookVerifier(Secret);
		Assert.That(verifier.Verify(null, Body), Is.False);
		Assert.That(verifier.Verify("garbage", Body), Is.False);
		Assert.That(verifier.Verify($"1/MD5/{Sign(Body)}", Body), Is.False);
	}

	[Test]
	public void EmptySecretIsRejected() =>
		Assert.Throws<ArgumentException>(() => new WorldpayWebhookVerifier(""));

	[Test]
	public void ReadsEveryMemberOfAnEvent()
	{
		var body = """{"eventId":"evt-1","eventTimestamp":"2026-01-02T03:04:05.678Z","eventDetails":{"type":"authorized","transactionReference":"order-1","links":[{"rel":"payment:cancel"}]}}""";

		var webhookEvent = WorldpayWebhookVerifier.Parse(body);

		Assert.That(webhookEvent.EventId, Is.EqualTo("evt-1"));
		Assert.That(webhookEvent.EventTimestamp, Is.EqualTo("2026-01-02T03:04:05.678Z"));
		Assert.That(webhookEvent.Type, Is.EqualTo(WorldpayWebhookEventTypes.Authorized));
		Assert.That(webhookEvent.TransactionReference, Is.EqualTo("order-1"));
		Assert.That((string)webhookEvent.Details!["links"][0].rel, Is.EqualTo("payment:cancel"));
	}

	[Test]
	public void ReadsAnEventWithoutDetails()
	{
		var webhookEvent = WorldpayWebhookVerifier.Parse("""{"eventId":"evt-2"}""");

		Assert.That(webhookEvent.EventId, Is.EqualTo("evt-2"));
		Assert.That(webhookEvent.Type, Is.Null);
		Assert.That(webhookEvent.Details, Is.Null);
	}

	[Test]
	public void NullBodyHoldsNoEvent() =>
		Assert.Throws<ArgumentException>(() => WorldpayWebhookVerifier.Parse("null"));

	[Test]
	public void EventTypesAreDistinctDocumentedValues()
	{
		var values = typeof(WorldpayWebhookEventTypes).GetFields().Select(field => (string)field.GetRawConstantValue()!).ToList();

		Assert.That(values, Is.Unique);
		Assert.That(values, Has.Member("sentForSettlement").And.Member("chargebackReversed"));
	}
}