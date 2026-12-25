namespace PaymentProviders.Api.Worldpay.Models;

public static class PaymentsThreeDSUserType
{
    public const string GuestUser = "guestUser";

    public const string RegisteredUser = "registeredUser";

    public const string FederatedAccount = "federatedAccount";

    public const string IssuerCredentials = "issuerCredentials";

    public const string ThirdPartyAuthentication = "thirdPartyAuthentication";

    public const string FidoAuthenticator = "fidoAuthenticator";
}
