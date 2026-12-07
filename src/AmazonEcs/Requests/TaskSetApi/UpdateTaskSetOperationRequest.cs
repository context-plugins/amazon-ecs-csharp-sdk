using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskSetApi;

/// <summary>
/// The inputs of the UpdateTaskSet operation.
/// </summary>
public sealed record UpdateTaskSetOperationRequest
{
    public required XAmzTargetUpdateTaskSet XAmzTarget { get; init; }
}
