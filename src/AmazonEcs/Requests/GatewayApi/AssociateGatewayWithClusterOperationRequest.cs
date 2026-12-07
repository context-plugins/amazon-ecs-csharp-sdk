using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.GatewayApi;

/// <summary>
/// The inputs of the AssociateGatewayWithCluster operation.
/// </summary>
public sealed record AssociateGatewayWithClusterOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceGatewayApi XAmzTarget { get; init; }
}
