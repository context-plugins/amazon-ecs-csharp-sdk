using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskSetApi;

/// <summary>
/// The inputs of the DeleteTaskSet operation.
/// </summary>
public sealed record DeleteTaskSetOperationRequest
{
    public required XAmzTargetDeleteTaskSet XAmzTarget { get; init; }
}
