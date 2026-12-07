using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ExpressGatewayService;

/// <summary>
/// The inputs of the DeleteExpressGatewayService operation.
/// </summary>
public sealed record DeleteExpressGatewayServiceOperationRequest
{
    public required XAmzTargetDeleteExpressGatewayService XAmzTarget { get; init; }
}
