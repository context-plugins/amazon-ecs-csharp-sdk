using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the DiscoverPollEndpoint operation.
/// </summary>
public sealed record DiscoverPollEndpointOperationRequest
{
    public required XAmzTargetDiscoverPollEndpoint XAmzTarget { get; init; }
}
