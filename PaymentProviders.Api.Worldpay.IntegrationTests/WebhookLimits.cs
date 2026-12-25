using System.Reflection;
using PaymentProviders.Api.Worldpay.Webhooks;

namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>
/// The event types of <see cref="WorldpayWebhookEventTypes"/> no test can have delivered, each with the reason.
/// Authorizing and cancelling a payment are API calls and are delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The event types the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[] { WorldpayWebhookEventTypes.Authorized, WorldpayWebhookEventTypes.Cancelled };

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();
		foreach (var type in LibraryTypes().Except(Delivered))
			reasons[type] = Reason(type);
		return reasons;
	}

	private static string Reason(string type)
	{
		if (type is WorldpayWebhookEventTypes.ChargedBack or WorldpayWebhookEventTypes.ChargebackReversed or WorldpayWebhookEventTypes.DisputeReserveReleased)
			return "Follows a dispute raised by a card holder's bank, which a test cannot start.";
		if (type is WorldpayWebhookEventTypes.Refused or WorldpayWebhookEventTypes.Error or WorldpayWebhookEventTypes.Expired)
			return "Follows a failure or a timeout on the acquirer side, which a test cannot cause on demand.";
		return "Follows the settlement or refund of a payment, which the test environment performs later, not within a test run.";
	}

	/// <summary>Every event type constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryTypes() =>
		typeof(WorldpayWebhookEventTypes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}