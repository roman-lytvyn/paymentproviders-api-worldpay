# Worldpay API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fworldpay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/worldpay/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fworldpay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/worldpay/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fworldpay%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/worldpay/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Worldpay)](https://www.nuget.org/packages/PaymentProviders.Api.Worldpay)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Worldpay)](https://www.nuget.org/packages/PaymentProviders.Api.Worldpay)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/worldpay/-/blob/main/LICENSE)

A typed client for the [Access Worldpay Payments API](https://docs.worldpay.com/access/products/payments): authorize a
card payment, settle, cancel, refund and reverse it, and handle 3DS. It covers the Payments API only, not the other
Access Worldpay products.

- **Test and live.** Calls go to the test environment unless you ask for the live one.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Worldpay's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Worldpay
```

## Quick start

1. Worldpay issues the API username and password for each service when it sets up your account; they come from your
   Worldpay contact or the setup email. See the [Worldpay Access docs](https://docs.worldpay.com/access/).
2. Authorize a card payment in the test environment:

```csharp
using PaymentProviders.Api.Worldpay;
using PaymentProviders.Api.Worldpay.Models;

var worldpay = WorldpayApiClient.Create(username, password);

var payment = await worldpay.Payments.CreateAsync(new PaymentRequest
{
    TransactionReference = "order-1",
    Merchant = new Merchant { Entity = merchantEntity },
    Instruction = new PaymentsInstruction
    {
        Method = "card",
        PaymentInstrument = new PaymentsInstructionPaymentInstrument
        {
            Type = "plain",
            CardNumber = "4444333322221111",
            CardHolderName = "Jane Doe",
            ExpiryDate = new ExpiryDate { Month = 5, Year = 2035 }
        },
        Value = new InstructionValue { Currency = "GBP", Amount = 250 }
    }
});

if (payment.IsSuccess)
    Console.WriteLine(payment.Value!.Outcome);
```

Pass `WorldpayEnvironment.Live` as the third argument of `Create` to move real money.

## Common tasks

The amount has an implied decimal: `250` in GBP is 2.50.

Every follow-up call takes the link Worldpay returned in the `Actions` of the payment, as `linkData`. The links are
shown below with their `Href`.

### Settle a payment

```csharp
var settle = await worldpay.Payments.SettleAsync(payment.Value!.Actions!.SettlePayment!.Href!);
```

`PartialSettleAsync` settles part of the amount.

### Cancel a payment

```csharp
var cancel = await worldpay.Payments.CancelAsync(payment.Value!.Actions!.CancelPayment!.Href!);
```

`PartialCancelAsync` cancels part of the amount.

### Refund a payment

```csharp
var refund = await worldpay.Payments.RefundAsync(settle.Value!.Links!.Self!.Href!);
```

`PartialRefundAsync` refunds part of the amount, and `ReverseAsync` reverses a payment.

### Look up a payment

```csharp
var events = await worldpay.Payments.QueryAsync(payment.Value!.Links!.Self!.Href!);
```

### Go through 3DS

When the outcome asks for device data, send the collection reference, then complete the challenge when Worldpay
asks for one:

```csharp
var next = await worldpay.Payments.SupplyThreeDsDeviceDataAsync(href, new DeviceDataRequest
{
    CollectionReference = collectionReference
});

var finished = await worldpay.Payments.CompleteThreeDsChallengeAsync(challengeHref);
```

## Handling responses

Calls return `WorldpayResponse<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Worldpay accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Worldpay reported, `null` when the call succeeded |
| `CorrelationId` | the `WP-CorrelationId` of the answer, to quote when asking Worldpay about a call |

`IsSuccess` says that Worldpay answered the request, not that the payment went through: read the `Outcome` of the
answer, for example `authorized` or `refused`.

```csharp
var response = await worldpay.Payments.QueryAsync(href);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error!.ErrorName} {response.Error.Message}");
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var events = await worldpay.Payments.QueryAsync(href, cancellationToken: timeout.Token);
```

The API version, the environment and the request timeout are settings. The third argument of the constructor takes
your own `HttpMessageHandler`, for example for a proxy:

```csharp
var worldpay = new WorldpayApiClient(new WorldpayApiSettings
{
    Username = username,
    Password = password,
    Environment = WorldpayEnvironment.Live,
    ApiVersion = "2024-06-01",
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

`WorldpayRequestOptions.ApiVersion` changes the `WP-Api-Version` of a single call.

## Webhooks

Ask your Worldpay Implementation Manager to enable the `Event-Signature` header and to give you the shared secret.
Check the header against the **raw** request body before trusting it:

```csharp
using PaymentProviders.Api.Worldpay.Webhooks;

var verifier = new WorldpayWebhookVerifier(sharedSecret);

app.MapPost("/worldpay/events", async (HttpRequest request) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!verifier.Verify(request.Headers["Event-Signature"], body))
        return Results.BadRequest();

    var webhookEvent = WorldpayWebhookVerifier.Parse(body);

    if (webhookEvent.Type == WorldpayWebhookEventTypes.Settled)
    {
        // handle webhookEvent.TransactionReference
    }

    return Results.Ok();
});
```

The header holds `keyId/SHA256/signature` and may hold several such entries; a match on any of them is accepted.
`WorldpayWebhookEventTypes` lists the event types, and `WebhookEvent.Details` holds every member of the
`eventDetails` of the event.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var worldpay = new WorldpayApiClient(new WorldpayApiSettings { Username = username, Password = password }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your credentials and card details. Do not write them to logs as they are.

## Running the tests

The unit tests need no Worldpay account:

```
dotnet test PaymentProviders.Api.Worldpay.UnitTests
```

The integration tests call the Worldpay test environment with test credentials. Provide them through the
`WORLDPAY_USERNAME`, `WORLDPAY_PASSWORD` and `WORLDPAY_ENTITY` environment variables (or a JSON file with `username`,
`password` and `entity` members, named by `WORLDPAY_KEY_FILE`) and run:

```
dotnet test PaymentProviders.Api.Worldpay.IntegrationTests
```

Without credentials these tests are skipped. The webhook tests additionally need `WEBHOOK_INBOX_URL`,
`WEBHOOK_INBOX_TOKEN` and `WORLDPAY_WEBHOOK_CHANNEL`: Worldpay gets the webhook address from its Implementation
Manager, so the address of the account has to point at that channel of a public inbox. The tests then wait for the real
deliveries and, when `WORLDPAY_WEBHOOK_SECRET` is set, check their signatures.

Every endpoint of the client is called, or listed with the reason in `SandboxLimits.cs`; the run writes
`endpoints.txt` with one line per endpoint, and the endpoints badge above is built from it. Webhook event types that a
test cannot trigger are listed with their reason in `WebhookLimits.cs`.
## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because creating a Worldpay account failed with an internal server error. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](LICENSE)
