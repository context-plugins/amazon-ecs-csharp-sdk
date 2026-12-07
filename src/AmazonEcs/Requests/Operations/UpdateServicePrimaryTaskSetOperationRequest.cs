using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the UpdateServicePrimaryTaskSet operation.
/// </summary>
public sealed record UpdateServicePrimaryTaskSetOperationRequest
{
    public required XAmzTargetUpdateServicePrimaryTaskSet XAmzTarget { get; init; }
}
