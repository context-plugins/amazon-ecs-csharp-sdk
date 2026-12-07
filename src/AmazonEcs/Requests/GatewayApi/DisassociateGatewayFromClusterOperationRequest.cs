using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.GatewayApi;

/// <summary>
/// The inputs of the DisassociateGatewayFromCluster operation.
/// </summary>
public sealed record DisassociateGatewayFromClusterOperationRequest
{
    public required XAmzTargetDisassociateGatewayFromCluster XAmzTarget { get; init; }
}
