using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Clusters;

/// <summary>
/// The inputs of the CreateCluster operation.
/// </summary>
public sealed record CreateClusterOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceClustersApi XAmzTarget { get; init; }
}
