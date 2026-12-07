using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the GetTaskProtection operation.
/// </summary>
public sealed record GetTaskProtectionOperationRequest
{
    public required XAmzTargetGetTaskProtection XAmzTarget { get; init; }
}
