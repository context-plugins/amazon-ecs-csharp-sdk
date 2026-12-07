using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the UpdateContainerInstancesState operation.
/// </summary>
public sealed record UpdateContainerInstancesStateOperationRequest
{
    public required XAmzTargetUpdateContainerInstancesState XAmzTarget { get; init; }
}
