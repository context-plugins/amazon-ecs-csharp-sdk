using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the StartTask operation.
/// </summary>
public sealed record StartTaskOperationRequest
{
    public required XAmzTargetStartTask XAmzTarget { get; init; }
}
