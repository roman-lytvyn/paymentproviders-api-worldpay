using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldpay.Models;

public class Customer
{
    [JsonProperty("customerId")]
    public string? CustomerId { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("documentReference")]
    public string? DocumentReference { get; set; }
}
