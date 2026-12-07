using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the ListTaskDefinitionFamilies operation.
/// </summary>
public sealed record ListTaskDefinitionFamiliesOperationRequest
{
    public required XAmzTargetListTaskDefinitionFamilies XAmzTarget { get; init; }
}
