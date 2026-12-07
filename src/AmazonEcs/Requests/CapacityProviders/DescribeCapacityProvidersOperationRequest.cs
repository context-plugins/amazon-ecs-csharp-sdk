using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.CapacityProviders;

/// <summary>
/// The inputs of the DescribeCapacityProviders operation.
/// </summary>
public sealed record DescribeCapacityProvidersOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi XAmzTarget { get; init; }
}
