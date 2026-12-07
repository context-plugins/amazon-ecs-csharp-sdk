using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the UntagResource3 operation.
/// </summary>
public sealed record UntagResource3Request
{
    public required XAmzTargetUntagResource XAmzTarget { get; init; }
}
