using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsRecipientAccount
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <seealso cref="PaymentsRecipientAccountIdentifierType"/>
    [JsonProperty("identifierType")]
    public string? IdentifierType { get; set; }

    [JsonProperty("iban")]
    public string? Iban { get; set; }

    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("swiftBic")]
    public string? SwiftBic { get; set; }

    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    [JsonProperty("emailAddress")]
    public string? EmailAddress { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("socialNetworkReference")]
    public string? SocialNetworkReference { get; set; }

    [JsonProperty("walletReference")]
    public string? WalletReference { get; set; }
}
