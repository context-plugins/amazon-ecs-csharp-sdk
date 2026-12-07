using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Clusters;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceOperationRequest
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
