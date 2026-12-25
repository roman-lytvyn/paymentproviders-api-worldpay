namespace PaymentProviders.Api.Worldpay.Models;

public static class QueryEventsResponseLastEvent
{
    public const string Authorized = "Authorized";

    public const string Refused = "Refused";

    public const string SentForSettlement = "Sent for Settlement";

    public const string SentForRefund = "Sent for Refund";

    public const string SentForCancellation = "Sent for Cancellation";

    public const string RefundFailed = "Refund failed";

    public const string SettlementFailed = "Settlement failed";

    public const string Settled = "Settled";

    public const string Refunded = "Refunded";

    public const string Error = "Error";

    public const string Expired = "Expired";
}
