using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the TagResource3 operation.
/// </summary>
public sealed record TagResource3Request
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
