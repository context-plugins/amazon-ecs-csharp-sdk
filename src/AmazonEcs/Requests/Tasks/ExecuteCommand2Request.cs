using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the ExecuteCommand2 operation.
/// </summary>
public sealed record ExecuteCommand2Request
{
    public required XAmzTargetExecuteCommand XAmzTarget { get; init; }
}
