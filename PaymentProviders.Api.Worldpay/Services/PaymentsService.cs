using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldpay.Models;
using PaymentProviders.Api.Worldpay.Transport;

namespace PaymentProviders.Api.Worldpay.Services;

public sealed partial class PaymentsService
{
    private readonly WorldpayTransport _transport;

    internal PaymentsService(WorldpayTransport transport) => _transport = transport;

    public Task<WorldpayResponse<QueryEventsResponse>> QueryAsync(string linkData, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Query(linkData, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<SettleResponse>> SettleAsync(string linkData, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Settle(linkData, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<PartialSettleResponse>> PartialSettleAsync(string linkData, PaymentsPartialSettleRequest request, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.PartialSettle(linkData, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<RefundResponse>> RefundAsync(string linkData, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Refund(linkData, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<PartialRefundResponse>> PartialRefundAsync(string linkData, PaymentsPartialRefundRequest request, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.PartialRefund(linkData, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<CancelResponse>> CancelAsync(string linkData, PaymentsCancelRequest? request = null, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Cancel(linkData, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<PaymentsResponse201>> CreateAsync(PaymentRequest request, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<PartialCancelResponse>> PartialCancelAsync(string linkData, PaymentsPartialCancelRequest request, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.PartialCancel(linkData, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<IncreaseAuthorizationResponse>> IncreaseAuthorizedAmountAsync(string linkData, PaymentsIncreaseAuthorizedAmountRequest request, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.IncreaseAuthorizedAmount(linkData, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<ReversalResponse>> ReverseAsync(string linkData, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Reverse(linkData, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<DeviceDataResponse201>> SupplyThreeDsDeviceDataAsync(string linkData, DeviceDataRequest? request = null, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.SupplyThreeDsDeviceData(linkData, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<WorldpayResponse<ChallengeResponse201>> CompleteThreeDsChallengeAsync(string linkData, WorldpayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.CompleteThreeDsChallenge(linkData, _transport.Headers(requestOptions), cancellationToken));
}
