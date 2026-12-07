using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the UntagResource4 operation.
/// </summary>
public sealed record UntagResource4Request
{
    public required XAmzTargetUntagResource XAmzTarget { get; init; }
}
