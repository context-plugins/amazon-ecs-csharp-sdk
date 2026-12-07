using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ExpressGatewayService;

/// <summary>
/// The inputs of the UpdateExpressGatewayService operation.
/// </summary>
public sealed record UpdateExpressGatewayServiceOperationRequest
{
    public required XAmzTargetUpdateExpressGatewayService XAmzTarget { get; init; }
}
