using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class AccountHistory
{
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    [JsonProperty("passwordModifiedAt")]
    public string? PasswordModifiedAt { get; set; }

    [JsonProperty("paymentAccountEnrolledAt")]
    public string? PaymentAccountEnrolledAt { get; set; }
}
