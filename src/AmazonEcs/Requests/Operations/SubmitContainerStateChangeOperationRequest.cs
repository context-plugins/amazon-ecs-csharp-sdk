using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the SubmitContainerStateChange operation.
/// </summary>
public sealed record SubmitContainerStateChangeOperationRequest
{
    public required XAmzTargetSubmitContainerStateChange XAmzTarget { get; init; }
}
