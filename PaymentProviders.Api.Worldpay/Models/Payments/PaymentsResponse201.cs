using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsResponse201
{
    [JsonProperty("outcome")]
    public string? Outcome { get; set; }

    [JsonProperty("transactionReference")]
    public string? TransactionReference { get; set; }

    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }

    [JsonProperty("commandId")]
    public string? CommandId { get; set; }

    [JsonProperty("merchant")]
    public PaymentsResponseMerchant? Merchant { get; set; }

    [JsonProperty("paymentInstrument")]
    public PaymentsResponsePaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("updatedPaymentInstrument")]
    public PaymentsUpdatedPaymentInstrument? UpdatedPaymentInstrument { get; set; }

    [JsonProperty("issuer")]
    public Issuer? Issuer { get; set; }

    [JsonProperty("riskFactors")]
    public List<RiskFactor>? RiskFactors { get; set; }

    [JsonProperty("fraud")]
    public Fraud? Fraud { get; set; }

    [JsonProperty("threeDS")]
    public ThreeDS? ThreeDS { get; set; }

    [JsonProperty("exemption")]
    public PaymentsExemption? Exemption { get; set; }

    [JsonProperty("schemeReference")]
    public string? SchemeReference { get; set; }

    [JsonProperty("schemeSupplementaryReference")]
    public string? SchemeSupplementaryReference { get; set; }

    [JsonProperty("token")]
    public Token? Token { get; set; }

    [JsonProperty("amounts")]
    public Amounts? Amounts { get; set; }

    [JsonProperty("_links")]
    public PaymentsLink? Links { get; set; }

    [JsonProperty("_actions")]
    public PaymentsResponse201Actions? Actions { get; set; }

    [JsonProperty("refusalDescription")]
    public string? RefusalDescription { get; set; }

    [JsonProperty("refusalCode")]
    public string? RefusalCode { get; set; }

    [JsonProperty("advice")]
    public Advice? Advice { get; set; }

    [JsonProperty("score")]
    public decimal? Score { get; set; }

    [JsonProperty("reason")]
    public List<string>? Reason { get; set; }

    [JsonProperty("deviceDataCollection")]
    public DeviceDataCollection? DeviceDataCollection { get; set; }
}
