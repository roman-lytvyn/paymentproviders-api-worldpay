using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class TransactionHistory
{
    [JsonProperty("attemptsLastDay")]
    public long? AttemptsLastDay { get; set; }

    [JsonProperty("attemptsLastYear")]
    public long? AttemptsLastYear { get; set; }

    [JsonProperty("completedLastSixMonths")]
    public long? CompletedLastSixMonths { get; set; }

    [JsonProperty("addCardsLastDay")]
    public long? AddCardsLastDay { get; set; }

    [JsonProperty("shippingAddressFirstUsedAt")]
    public string? ShippingAddressFirstUsedAt { get; set; }
}
