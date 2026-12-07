using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ContainerInstances;

/// <summary>
/// The inputs of the DescribeContainerInstances operation.
/// </summary>
public sealed record DescribeContainerInstancesOperationRequest
{
    public required XAmzTargetDescribeContainerInstances XAmzTarget { get; init; }
}
