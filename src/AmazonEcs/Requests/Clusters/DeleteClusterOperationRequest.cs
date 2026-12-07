using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Clusters;

/// <summary>
/// The inputs of the DeleteCluster operation.
/// </summary>
public sealed record DeleteClusterOperationRequest
{
    public required XAmzTargetDeleteCluster XAmzTarget { get; init; }
}
