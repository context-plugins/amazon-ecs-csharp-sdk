using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeServiceRevisions operation.
/// </summary>
public sealed record DescribeServiceRevisionsOperationRequest
{
    public required XAmzTargetDescribeServiceRevisions XAmzTarget { get; init; }
}
