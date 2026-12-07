using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Clusters;

/// <summary>
/// The inputs of the ListClusters operation.
/// </summary>
public sealed record ListClustersOperationRequest
{
    public required XAmzTargetListClusters XAmzTarget { get; init; }
}
