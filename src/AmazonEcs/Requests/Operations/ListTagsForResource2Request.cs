using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the ListTagsForResource2 operation.
/// </summary>
public sealed record ListTagsForResource2Request
{
    public required XAmzTargetListTagsForResource XAmzTarget { get; init; }
}
