using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Routing
{
    /// <seealso cref="RoutingPreferredCardBrand"/>
    [JsonProperty("preferredCardBrand")]
    public string? PreferredCardBrand { get; set; }
}
