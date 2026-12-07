using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ContainerInstances;

/// <summary>
/// The inputs of the DeregisterContainerInstance operation.
/// </summary>
public sealed record DeregisterContainerInstanceOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi XAmzTarget { get; init; }
}
