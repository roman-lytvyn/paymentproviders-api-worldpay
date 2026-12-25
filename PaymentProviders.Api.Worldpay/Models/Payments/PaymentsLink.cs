using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsLink
{
    [JsonProperty("self")]
    public Self? Self { get; set; }
}
