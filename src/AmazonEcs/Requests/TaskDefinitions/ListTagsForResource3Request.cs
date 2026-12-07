using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the ListTagsForResource3 operation.
/// </summary>
public sealed record ListTagsForResource3Request
{
    public required XAmzTargetListTagsForResource XAmzTarget { get; init; }
}
