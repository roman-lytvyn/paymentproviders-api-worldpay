using System.Text.Json;

namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>
/// Settings of the Worldpay account the integration tests run against. Each value comes from an environment variable,
/// with a JSON key file as the fallback. The file is named by <c>WORLDPAY_KEY_FILE</c> and holds the members named in brackets:
/// <list type="bullet">
/// <item><c>WORLDPAY_USERNAME</c> [<c>username</c>] - the API username of the test environment.</item>
/// <item><c>WORLDPAY_PASSWORD</c> [<c>password</c>] - the password of the same credentials.</item>
/// <item><c>WORLDPAY_ENTITY</c> [<c>entity</c>] - the merchant entity payments are made for.</item>
/// <item><c>WORLDPAY_WEBHOOK_SECRET</c> [<c>webhookSecret</c>] - optional, the shared secret that signs webhooks.</item>
/// <item><c>WORLDPAY_WEBHOOK_CHANNEL</c> [<c>webhookChannel</c>] - optional, the inbox channel the account's webhook address points at.</item>
/// </list>
/// </summary>
public static class WorldpayTestConfig
{
	public static string? Username => Read("WORLDPAY_USERNAME", "username");

	public static string? Password => Read("WORLDPAY_PASSWORD", "password");

	public static string? Entity => Read("WORLDPAY_ENTITY", "entity");

	public static string? WebhookSecret => Read("WORLDPAY_WEBHOOK_SECRET", "webhookSecret");

	public static string? WebhookChannel => Read("WORLDPAY_WEBHOOK_CHANNEL", "webhookChannel");

	public static bool IsComplete => Username != null && Password != null && Entity != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("WORLDPAY_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}