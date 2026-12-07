using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the UpdateTaskProtection operation.
/// </summary>
public sealed record UpdateTaskProtectionOperationRequest
{
    public required XAmzTargetUpdateTaskProtection XAmzTarget { get; init; }
}
