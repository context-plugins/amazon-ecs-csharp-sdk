using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the UpdateContainerAgent operation.
/// </summary>
public sealed record UpdateContainerAgentOperationRequest
{
    public required XAmzTargetUpdateContainerAgent XAmzTarget { get; init; }
}
