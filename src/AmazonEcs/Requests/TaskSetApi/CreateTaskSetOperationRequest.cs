using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskSetApi;

/// <summary>
/// The inputs of the CreateTaskSet operation.
/// </summary>
public sealed record CreateTaskSetOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceTaskSetApi XAmzTarget { get; init; }
}
