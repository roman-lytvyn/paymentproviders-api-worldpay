using System.Reflection;

namespace PaymentProviders.Api.Worldpay.UnitTests;

/// <summary>Calls every operation of every service once, against a stub.</summary>
public class AllOperationsTests
{
	private static IEnumerable<TestCaseData> Operations() =>
		from property in typeof(WorldpayApiClient).GetProperties()
		from method in property.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
		where typeof(Task).IsAssignableFrom(method.ReturnType)
		select new TestCaseData(property, method).SetName($"{property.Name}.{method.Name}");

	[TestCaseSource(nameof(Operations))]
	public async Task SendsOneRequest(PropertyInfo service, MethodInfo method)
	{
		var stub = new StubHandler();
		var arguments = method.GetParameters().Select(Argument).ToArray();

		var call = (Task)method.Invoke(service.GetValue(stub.Client()), arguments)!;
		await call;

		Assert.That(stub.Requests, Has.Count.EqualTo(1));
		var request = stub.Requests[0];
		var path = Uri.UnescapeDataString(request.RequestUri!.AbsolutePath);
		Assert.That(path, Does.Not.Contain("{").And.Not.Contain("//"));
		TestClient.AssertSignedIn(request);

		var result = (WorldpayResponse)call.GetType().GetProperty("Result")!.GetValue(call)!;
		Assert.That((int)result.StatusCode, Is.EqualTo(200));
	}

	private static object? Argument(ParameterInfo parameter)
	{
		var type = parameter.ParameterType;
		if (parameter.HasDefaultValue)
			return type == typeof(CancellationToken) ? CancellationToken.None : null;
		if (type == typeof(string))
			return parameter.Name + "-1";
		if (type == typeof(IEnumerable<string>))
			return new[] { "first", "second" };
		return Activator.CreateInstance(type);
	}
}
