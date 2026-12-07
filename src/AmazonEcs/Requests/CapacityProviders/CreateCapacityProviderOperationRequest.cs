using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.CapacityProviders;

/// <summary>
/// The inputs of the CreateCapacityProvider operation.
/// </summary>
public sealed record CreateCapacityProviderOperationRequest
{
    public required XAmzTargetCreateCapacityProvider XAmzTarget { get; init; }
}
