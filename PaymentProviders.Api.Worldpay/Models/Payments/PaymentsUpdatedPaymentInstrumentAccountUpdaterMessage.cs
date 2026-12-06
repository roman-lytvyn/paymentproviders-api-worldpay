namespace PaymentProviders.Api.Worldpay.Models;

public static class PaymentsUpdatedPaymentInstrumentAccountUpdaterMessage
{
    public const string TheMerchantIsNotRegisteredInTheUpdateProgram = "The merchant is not registered in the update program";

    public const string TheAccountNumberWasChanged = "The account number was changed";

    public const string TheAccountWasClosed = "The account was closed";

    public const string TheExpiryWasChanged = "The expiry was changed";

    public const string TheIssuingBankDoesNotParticipateInTheUpdateProgram = "The issuing bank does not participate in the update program";

    public const string ContactTheCardholderForUpdatedInformation = "Contact the cardholder for updated information";

    public const string NoMatchFound = "No match found";

    public const string NoChangesFound = "No changes found";
}
