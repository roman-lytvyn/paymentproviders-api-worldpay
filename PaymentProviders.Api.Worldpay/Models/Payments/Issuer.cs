using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Issuer
{
    [JsonProperty("authorizationCode")]
    public string? AuthorizationCode { get; set; }
}
