using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the TagResource4 operation.
/// </summary>
public sealed record TagResource4Request
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
