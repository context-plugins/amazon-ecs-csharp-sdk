using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Daemon;

/// <summary>
/// The inputs of the DeleteDaemon operation.
/// </summary>
public sealed record DeleteDaemonOperationRequest
{
    public required XAmzTargetDeleteDaemon XAmzTarget { get; init; }
}
