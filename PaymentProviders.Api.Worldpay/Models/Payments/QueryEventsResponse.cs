using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class QueryEventsResponse
{
    /// <seealso cref="QueryEventsResponseLastEvent"/>
    [JsonProperty("lastEvent")]
    public string? LastEvent { get; set; }

    [JsonProperty("_actions")]
    public QueryActionList? Actions { get; set; }
}
