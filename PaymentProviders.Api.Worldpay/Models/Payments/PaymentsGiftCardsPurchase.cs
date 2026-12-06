using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class PaymentsGiftCardsPurchase
{
    [JsonProperty("totalValue")]
    public Value? TotalValue { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }
}
