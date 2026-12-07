using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Daemon;

/// <summary>
/// The inputs of the DescribeDaemon operation.
/// </summary>
public sealed record DescribeDaemonOperationRequest
{
    public required XAmzTargetDescribeDaemon XAmzTarget { get; init; }
}
