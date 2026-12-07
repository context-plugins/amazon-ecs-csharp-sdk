using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ContainerInstances;

/// <summary>
/// The inputs of the RegisterContainerInstance operation.
/// </summary>
public sealed record RegisterContainerInstanceOperationRequest
{
    public required XAmzTargetRegisterContainerInstance XAmzTarget { get; init; }
}
