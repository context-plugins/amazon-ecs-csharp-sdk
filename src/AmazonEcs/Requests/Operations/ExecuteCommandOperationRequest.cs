using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the ExecuteCommand operation.
/// </summary>
public sealed record ExecuteCommandOperationRequest
{
    public required XAmzTargetExecuteCommand XAmzTarget { get; init; }
}
