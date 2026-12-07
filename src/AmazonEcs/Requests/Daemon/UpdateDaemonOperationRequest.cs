using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Daemon;

/// <summary>
/// The inputs of the UpdateDaemon operation.
/// </summary>
public sealed record UpdateDaemonOperationRequest
{
    public required XAmzTargetUpdateDaemon XAmzTarget { get; init; }
}
