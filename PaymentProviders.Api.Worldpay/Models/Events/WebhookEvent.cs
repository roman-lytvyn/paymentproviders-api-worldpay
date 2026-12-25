using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Worldpay.Transport;

namespace PaymentProviders.Api.Worldpay.Models;

/// <summary>A webhook event. Its <see cref="Type"/> is one of <see cref="Webhooks.WorldpayWebhookEventTypes"/>.</summary>
[JsonConverter(typeof(Webhooks.WorldpayWebhookEventConverter))]
public class WebhookEvent
{
    [JsonProperty("eventId")]
    public string? EventId { get; set; }

    [JsonProperty("eventTimestamp")]
    public string? EventTimestamp { get; set; }

    /// <summary>The <c>type</c> of the <c>eventDetails</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The <c>transactionReference</c> of the <c>eventDetails</c>.</summary>
    [JsonProperty("transactionReference")]
    public string? TransactionReference { get; set; }

    /// <summary>Every member of the <c>eventDetails</c>, as Worldpay sent them.</summary>
    [JsonProperty("eventDetails")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Details { get; set; }
}