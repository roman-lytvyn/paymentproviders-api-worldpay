using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsThreeDS
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("version")]
    public string? Version { get; set; }

    /// <seealso cref="PaymentsThreeDSEci"/>
    [JsonProperty("eci")]
    public string? Eci { get; set; }

    [JsonProperty("authenticationValue")]
    public string? AuthenticationValue { get; set; }

    [JsonProperty("dsTransactionId")]
    public string? DsTransactionId { get; set; }

    [JsonProperty("cryptogramAlgorithm")]
    public string? CryptogramAlgorithm { get; set; }

    /// <seealso cref="PaymentsThreeDSChallengePreference"/>
    [JsonProperty("challengePreference")]
    public string? ChallengePreference { get; set; }

    /// <seealso cref="PaymentsThreeDSAuthenticationFlow"/>
    [JsonProperty("authenticationFlow")]
    public string? AuthenticationFlow { get; set; }

    [JsonProperty("networkScore")]
    public string? NetworkScore { get; set; }

    [JsonProperty("brand")]
    public string? Brand { get; set; }

    [JsonProperty("mode")]
    public string? Mode { get; set; }

    [JsonProperty("challenge")]
    public Challenge? Challenge { get; set; }

    [JsonProperty("deviceData")]
    public DeviceData? DeviceData { get; set; }

    [JsonProperty("previousSuspiciousActivity")]
    public bool? PreviousSuspiciousActivity { get; set; }

    /// <seealso cref="PaymentsThreeDSUserType"/>
    [JsonProperty("userType")]
    public string? UserType { get; set; }

    [JsonProperty("accountHistory")]
    public AccountHistory? AccountHistory { get; set; }

    [JsonProperty("reorder")]
    public bool? Reorder { get; set; }

    [JsonProperty("preOrderDate")]
    public string? PreOrderDate { get; set; }

    [JsonProperty("transactionHistory")]
    public TransactionHistory? TransactionHistory { get; set; }

    [JsonProperty("giftCardsPurchase")]
    public PaymentsGiftCardsPurchase? GiftCardsPurchase { get; set; }

    [JsonProperty("exemptionOnOutage")]
    public bool? ExemptionOnOutage { get; set; }

    /// <seealso cref="PaymentsThreeDSBypassOn"/>
    [JsonProperty("bypassOn")]
    public List<string>? BypassOn { get; set; }

    /// <seealso cref="PaymentsThreeDSContinueOn"/>
    [JsonProperty("continueOn")]
    public List<string>? ContinueOn { get; set; }
}
