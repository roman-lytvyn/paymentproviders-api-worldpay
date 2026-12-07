using System.Net.Http.Headers;
using System.Text;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Worldpay.Transport;

namespace PaymentProviders.Api.Worldpay;

/// <summary>
/// Entry point of the Access Worldpay Payments API. Each resource is a property with its operations; every call
/// returns a <see cref="WorldpayResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class WorldpayApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">API credentials and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public WorldpayApiClient(WorldpayApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.Username))
			throw new ArgumentException("Username is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.Password))
			throw new ArgumentException("Password is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var address = settings.Environment == WorldpayEnvironment.Live ? "https://access.worldpay.com" : "https://try.access.worldpay.com";
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(address) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Worldpay", typeof(WorldpayApiClient).Assembly.GetName().Version?.ToString(3)));
		var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.Username}:{settings.Password}"));
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new WorldpayTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client. The test environment is the default; pass <see cref="WorldpayEnvironment.Live"/> to move real money.</summary>
	public static WorldpayApiClient Create(string username, string password, WorldpayEnvironment environment = WorldpayEnvironment.Test) =>
		new(new WorldpayApiSettings { Username = username, Password = password, Environment = environment });
}
