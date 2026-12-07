using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AmazonEcsAmazonElasticContainerServiceEcsApi;

/// <summary>
/// The inputs of the DescribeServices operation.
/// </summary>
public sealed record DescribeServicesOperationRequest
{
    public required XAmzTargetDescribeServices XAmzTarget { get; init; }
}
