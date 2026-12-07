using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Clusters;

/// <summary>
/// The inputs of the DescribeClusters operation.
/// </summary>
public sealed record DescribeClustersOperationRequest
{
    public required XAmzTargetDescribeClusters XAmzTarget { get; init; }
}
