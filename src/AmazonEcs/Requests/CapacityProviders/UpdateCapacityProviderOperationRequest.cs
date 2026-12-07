using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.CapacityProviders;

/// <summary>
/// The inputs of the UpdateCapacityProvider operation.
/// </summary>
public sealed record UpdateCapacityProviderOperationRequest
{
    public required XAmzTargetUpdateCapacityProvider XAmzTarget { get; init; }
}
