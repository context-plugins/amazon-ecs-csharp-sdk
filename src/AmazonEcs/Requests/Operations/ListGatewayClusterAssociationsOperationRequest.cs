using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the ListGatewayClusterAssociations operation.
/// </summary>
public sealed record ListGatewayClusterAssociationsOperationRequest
{
    public required XAmzTargetListGatewayClusterAssociations XAmzTarget { get; init; }
}
