using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldpay.Models;
using Refit;

namespace PaymentProviders.Api.Worldpay.Services.Api;

internal interface IWorldpayPaymentsApi
{
    [Get("/api/payments/{linkData}")]
    Task<ApiResponse<QueryEventsResponse>> Query(string linkData, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/settlements")]
    Task<ApiResponse<SettleResponse>> Settle(string linkData, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/partialSettlements")]
    Task<ApiResponse<PartialSettleResponse>> PartialSettle(string linkData, [Body] PaymentsPartialSettleRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/refunds")]
    Task<ApiResponse<RefundResponse>> Refund(string linkData, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/partialRefunds")]
    Task<ApiResponse<PartialRefundResponse>> PartialRefund(string linkData, [Body] PaymentsPartialRefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/cancellations")]
    Task<ApiResponse<CancelResponse>> Cancel(string linkData, [Body] PaymentsCancelRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments")]
    Task<ApiResponse<PaymentsResponse201>> Create([Body] PaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/partialCancellations")]
    Task<ApiResponse<PartialCancelResponse>> PartialCancel(string linkData, [Body] PaymentsPartialCancelRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/incrementalAuthorizations")]
    Task<ApiResponse<IncreaseAuthorizationResponse>> IncreaseAuthorizedAmount(string linkData, [Body] PaymentsIncreaseAuthorizedAmountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/reversals")]
    Task<ApiResponse<ReversalResponse>> Reverse(string linkData, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/3dsDeviceData")]
    Task<ApiResponse<DeviceDataResponse201>> SupplyThreeDsDeviceData(string linkData, [Body] DeviceDataRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payments/{linkData}/3dsChallenges")]
    Task<ApiResponse<ChallengeResponse201>> CompleteThreeDsChallenge(string linkData, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
