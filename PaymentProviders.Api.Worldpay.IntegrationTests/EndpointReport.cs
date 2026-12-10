using System.Reflection;
using System.Text.RegularExpressions;
using Refit;

namespace PaymentProviders.Api.Worldpay.IntegrationTests;

/// <summary>
/// After a run, writes one line per endpoint of the client: <c>OK</c> (Worldpay accepted a call), <c>REFUSED</c> or
/// <c>NOT-RUN</c> (listed in <see cref="SandboxLimits"/> with the reason), <c>MISSING</c> (no result and no reason) or
/// <c>STALE</c> (listed as a limit although a call succeeded). The pipeline fails on the last two. The report goes to
/// the file named by <c>ENDPOINT_REPORT</c>, or next to the test assembly.
/// </summary>
[SetUpFixture]
public class EndpointReport
{
	public static IReadOnlyList<string> AllEndpoints() =>
		typeof(WorldpayApiClient).Assembly.GetTypes()
			.Where(type => type.IsInterface)
			.SelectMany(type => type.GetMethods())
			.Select(method => method.GetCustomAttribute<HttpMethodAttribute>())
			.Where(attribute => attribute != null)
			.Select(attribute => $"{attribute!.Method.Method} {attribute.Path.Split('?')[0]}")
			.Distinct()
			.OrderBy(endpoint => endpoint.Split(' ')[1], StringComparer.Ordinal)
			.ToList();

	[OneTimeTearDown]
	public void Write()
	{
		if (EndpointRecorder.Calls.IsEmpty)
			return;

		var endpoints = AllEndpoints();
		// A path with fewer placeholders wins, so that a literal segment is never taken for an ID.
		var patterns = endpoints
			.OrderBy(endpoint => endpoint.Count(c => c == '{'))
			.Select(endpoint => (Endpoint: endpoint, Pattern: new Regex("^" + Regex.Replace(Regex.Escape(endpoint), @"\\\{[^}]*}", "[^/]+") + "$")))
			.ToList();

		var statuses = EndpointRecorder.Calls
			.Select(call => (Endpoint: patterns.FirstOrDefault(p => p.Pattern.IsMatch($"{call.Method} {call.Path}")).Endpoint, call.Status))
			.Where(call => call.Endpoint != null)
			.ToLookup(call => call.Endpoint!, call => call.Status);

		var lines = endpoints.Select(endpoint =>
		{
			var succeeded = statuses[endpoint].Any(status => status is >= 200 and < 300);
			var seen = statuses[endpoint].Any() ? " [" + string.Join(",", statuses[endpoint].Distinct().OrderBy(s => s)) + "]" : "";
			if (SandboxLimits.Reasons.TryGetValue(endpoint, out var reason))
				return $"{(succeeded ? "STALE" : seen.Length > 0 ? "REFUSED" : "NOT-RUN")} {endpoint}{seen} - {reason}";
			return $"{(succeeded ? "OK" : "MISSING")} {endpoint}{seen}";
		}).ToList();

		var totals = lines.GroupBy(line => line.Split(' ')[0]).Select(group => $"{group.Key} {group.Count()}");
		lines.Insert(0, $"# {endpoints.Count} endpoints: {string.Join(", ", totals)}");

		var path = Environment.GetEnvironmentVariable("ENDPOINT_REPORT");
		if (string.IsNullOrWhiteSpace(path))
			path = Path.Combine(AppContext.BaseDirectory, "endpoints.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllLines(path, lines);
	}
}
