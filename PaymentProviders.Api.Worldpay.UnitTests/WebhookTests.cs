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
}
