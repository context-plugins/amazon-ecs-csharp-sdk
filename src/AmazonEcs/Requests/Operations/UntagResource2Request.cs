using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the UntagResource2 operation.
/// </summary>
public sealed record UntagResource2Request
{
    public required XAmzTargetUntagResource XAmzTarget { get; init; }
}
