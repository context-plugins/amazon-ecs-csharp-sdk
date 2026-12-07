using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateCluster operation.
/// </summary>
public sealed record UpdateClusterOperationRequest
{
    public required XAmzTargetUpdateCluster XAmzTarget { get; init; }
}
