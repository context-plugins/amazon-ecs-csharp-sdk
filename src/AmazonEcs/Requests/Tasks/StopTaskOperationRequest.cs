using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the StopTask operation.
/// </summary>
public sealed record StopTaskOperationRequest
{
    public required XAmzTargetStopTask XAmzTarget { get; init; }
}
