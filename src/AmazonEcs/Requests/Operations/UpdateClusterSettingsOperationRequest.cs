using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the UpdateClusterSettings operation.
/// </summary>
public sealed record UpdateClusterSettingsOperationRequest
{
    public required XAmzTargetUpdateClusterSettings XAmzTarget { get; init; }
}
