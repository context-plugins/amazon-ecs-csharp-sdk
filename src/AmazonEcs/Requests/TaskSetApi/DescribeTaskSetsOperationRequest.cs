using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskSetApi;

/// <summary>
/// The inputs of the DescribeTaskSets operation.
/// </summary>
public sealed record DescribeTaskSetsOperationRequest
{
    public required XAmzTargetDescribeTaskSets XAmzTarget { get; init; }
}
