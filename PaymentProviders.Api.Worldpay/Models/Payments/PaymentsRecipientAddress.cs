using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsRecipientAddress
{
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }
}
