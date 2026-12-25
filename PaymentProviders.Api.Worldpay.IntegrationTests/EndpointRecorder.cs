using System.Collections.Concurrent;

namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>Remembers every request the tests send and the status Worldpay answered with.</summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	public static ConcurrentQueue<(string Method, string Path, int Status)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var response = await base.SendAsync(request, cancellationToken);
		Calls.Enqueue((request.Method.Method, request.RequestUri!.AbsolutePath, (int)response.StatusCode));
		return response;
	}
}
