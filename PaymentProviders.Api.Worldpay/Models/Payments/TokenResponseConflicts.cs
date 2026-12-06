using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class TokenResponseConflicts
{
    [JsonProperty("conflictsExpiryDateTime")]
    public string? ConflictsExpiryDateTime { get; set; }

    [JsonProperty("schemeReference")]
    public string? SchemeReference { get; set; }

    [JsonProperty("paymentInstrument")]
    public TokenConflictPaymentInstrument? PaymentInstrument { get; set; }
}
