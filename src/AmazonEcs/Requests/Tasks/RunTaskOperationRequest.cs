using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the RunTask operation.
/// </summary>
public sealed record RunTaskOperationRequest
{
    public required XAmzTargetRunTask XAmzTarget { get; init; }
}
