using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the ListTaskDefinitionFamilies2 operation.
/// </summary>
public sealed record ListTaskDefinitionFamilies2Request
{
    public required XAmzTargetListTaskDefinitionFamilies XAmzTarget { get; init; }
}
