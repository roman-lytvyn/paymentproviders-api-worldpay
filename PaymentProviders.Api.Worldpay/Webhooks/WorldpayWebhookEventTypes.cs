namespace PaymentProviders.Api.Worldpay.Webhooks;

/// <summary>
/// The payment event types Worldpay sends to a webhook, the values of <see cref="Models.WebhookEvent.Type"/>.
/// </summary>
public static class WorldpayWebhookEventTypes
{
	/// <summary>A payment was authorized.</summary>
	public const string Authorized = "authorized";

	/// <summary>A payment was sent for settlement.</summary>
	public const string SentForSettlement = "sentForSettlement";

	/// <summary>A payment was settled.</summary>
	public const string Settled = "settled";

	/// <summary>The settlement of a payment failed.</summary>
	public const string SettlementFailed = "settlementFailed";

	/// <summary>A refund was sent to the acquirer.</summary>
	public const string SentForRefund = "sentForRefund";

	/// <summary>A payment was refunded.</summary>
	public const string Refunded = "refunded";

	/// <summary>A refund failed.</summary>
	public const string RefundFailed = "refundFailed";

	/// <summary>A cancellation was sent to the acquirer.</summary>
	public const string SentForCancellation = "sentForCancellation";

	/// <summary>A payment was cancelled.</summary>
	public const string Cancelled = "cancelled";

	/// <summary>A payment was refused.</summary>
	public const string Refused = "refused";

	/// <summary>A payment ended with an error.</summary>
	public const string Error = "error";

	/// <summary>An authorization expired.</summary>
	public const string Expired = "expired";

	/// <summary>A payment was charged back.</summary>
	public const string ChargedBack = "chargedBack";

	/// <summary>A chargeback was reversed.</summary>
	public const string ChargebackReversed = "chargebackReversed";

	/// <summary>The reserve held for a dispute was released.</summary>
	public const string DisputeReserveReleased = "disputeReserveReleased";
}
