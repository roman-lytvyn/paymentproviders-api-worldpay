using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Worldpay.Models;
using PaymentProviders.Api.Worldpay.Transport;

namespace PaymentProviders.Api.Worldpay.Webhooks;

/// <summary>
/// Checks that an event comes from Worldpay: <c>Event-Signature</c> holds <c>keyId/SHA256/signature</c>, where the
/// signature is the HMAC-SHA256 of the body, keyed with the shared secret. The header may hold several
/// such entries, separated by commas. The documentation does not state how the signature is encoded, so both the
/// hexadecimal and the Base64 form are accepted.
/// </summary>
public class WorldpayWebhookVerifier
{
	private readonly byte[] _secret;

	/// <param name="secret">The shared secret the Worldpay Implementation Manager supplied.</param>
	public WorldpayWebhookVerifier(string secret)
	{
		if (string.IsNullOrWhiteSpace(secret))
			throw new ArgumentException("A secret is required.", nameof(secret));

		_secret = Encoding.UTF8.GetBytes(secret);
	}

	/// <param name="signature">Value of the <c>Event-Signature</c> header.</param>
	/// <param name="body">The request body exactly as received.</param>
	public bool Verify(string? signature, string? body)
	{
		if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(body))
			return false;

		using var hmac = new HMACSHA256(_secret);
		var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body!));
		var hex = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
		var base64 = Convert.ToBase64String(hash);

		var matched = false;
		foreach (var entry in signature!.Split(','))
		{
			var parts = entry.Trim().Split('/');
			if (parts.Length == 3 && string.Equals(parts[1], "SHA256", StringComparison.OrdinalIgnoreCase))
			{
				var actual = parts[2].Trim();
				matched |= Same(hex, actual.ToLowerInvariant()) | Same(base64, actual);
			}
		}

		return matched;
	}

	/// <summary>Reads the event of a webhook.</summary>
	public static WebhookEvent Parse(string body) =>
		JsonConvert.DeserializeObject<WebhookEvent>(body, WorldpayTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no webhook.", nameof(body));

	private static bool Same(string expected, string actual)
	{
		if (expected.Length != actual.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < expected.Length; i++)
			difference |= expected[i] ^ actual[i];
		return difference == 0;
	}
}
