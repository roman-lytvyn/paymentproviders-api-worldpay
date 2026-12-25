using PaymentProviders.Api.Worldpay.Services;
using PaymentProviders.Api.Worldpay.Transport;

namespace PaymentProviders.Api.Worldpay;

public sealed partial class WorldpayApiClient
{
    public PaymentsService Payments { get; private set; } = null!;

    private void CreateServices(WorldpayTransport transport)
    {
        Payments = new PaymentsService(transport);
    }
}
