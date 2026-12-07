using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the PutClusterCapacityProviders operation.
/// </summary>
public sealed record PutClusterCapacityProvidersOperationRequest
{
    public required XAmzTargetPutClusterCapacityProviders XAmzTarget { get; init; }
}
