using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Shipping
{
    /// <seealso cref="ShippingMethod"/>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <seealso cref="ShippingTimeFrame"/>
    [JsonProperty("timeFrame")]
    public string? TimeFrame { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("address")]
    public PaymentsShippingAddress? Address { get; set; }
}
