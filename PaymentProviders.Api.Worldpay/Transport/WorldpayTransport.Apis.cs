using System;
using System.Net.Http;
using PaymentProviders.Api.Worldpay.Services.Api;
using Refit;

namespace PaymentProviders.Api.Worldpay.Transport;

internal sealed partial class WorldpayTransport
{
    internal IWorldpayPaymentsApi PaymentsApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        PaymentsApi = RestService.For<IWorldpayPaymentsApi>(client("default"), refitSettings);
    }
}
