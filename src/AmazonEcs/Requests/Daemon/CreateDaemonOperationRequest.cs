using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Daemon;

/// <summary>
/// The inputs of the CreateDaemon operation.
/// </summary>
public sealed record CreateDaemonOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceDaemonApi XAmzTarget { get; init; }
}
