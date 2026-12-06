using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsRecipient
{
    [JsonProperty("accountReference")]
    public string? AccountReference { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("address")]
    public PaymentsRecipientAddress? Address { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }
}
