using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the ListGatewayRoutes operation.
/// </summary>
public sealed record ListGatewayRoutesOperationRequest
{
    public required XAmzTargetListGatewayRoutes XAmzTarget { get; init; }
}
