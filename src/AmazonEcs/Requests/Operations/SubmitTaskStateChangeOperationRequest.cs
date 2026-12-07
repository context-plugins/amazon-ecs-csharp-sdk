using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the SubmitTaskStateChange operation.
/// </summary>
public sealed record SubmitTaskStateChangeOperationRequest
{
    public required XAmzTargetSubmitTaskStateChange XAmzTarget { get; init; }
}
