using System.Net;
using System.Text;

namespace PaymentProviders.Api.Worldpay.UnitTests;

/// <summary>Records the requests and answers them.</summary>
public class StubHandler : HttpMessageHandler
{
	private readonly Func<HttpRequestMessage, HttpResponseMessage> _respond;

	public StubHandler(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) =>
		_respond = respond ?? (_ => Json(HttpStatusCode.OK, "{}"));

	public List<HttpRequestMessage> Requests { get; } = new();

	public List<string> Bodies { get; } = new();

	public List<string?> ContentTypes { get; } = new();

	public static HttpResponseMessage Json(HttpStatusCode status, string json) =>
		new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		Requests.Add(request);
		Bodies.Add(request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken));
		ContentTypes.Add(request.Content?.Headers.ContentType?.ToString());

		var response = _respond(request);
		response.RequestMessage ??= request;
		return response;
	}
}
