using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the ListTagsForResource4 operation.
/// </summary>
public sealed record ListTagsForResource4Request
{
    public required XAmzTargetListTagsForResource XAmzTarget { get; init; }
}
