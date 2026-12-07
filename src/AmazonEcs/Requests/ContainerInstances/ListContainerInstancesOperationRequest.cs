using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ContainerInstances;

/// <summary>
/// The inputs of the ListContainerInstances operation.
/// </summary>
public sealed record ListContainerInstancesOperationRequest
{
    public required XAmzTargetListContainerInstances XAmzTarget { get; init; }
}
