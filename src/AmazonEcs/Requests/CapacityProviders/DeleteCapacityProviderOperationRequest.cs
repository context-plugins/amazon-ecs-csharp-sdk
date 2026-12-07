using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.CapacityProviders;

/// <summary>
/// The inputs of the DeleteCapacityProvider operation.
/// </summary>
public sealed record DeleteCapacityProviderOperationRequest
{
    public required XAmzTargetDeleteCapacityProvider XAmzTarget { get; init; }
}
