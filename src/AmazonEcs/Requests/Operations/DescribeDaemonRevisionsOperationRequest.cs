using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDaemonRevisions operation.
/// </summary>
public sealed record DescribeDaemonRevisionsOperationRequest
{
    public required XAmzTargetDescribeDaemonRevisions XAmzTarget { get; init; }
}
