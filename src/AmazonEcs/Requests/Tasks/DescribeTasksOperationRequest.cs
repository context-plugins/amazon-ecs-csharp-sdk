using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the DescribeTasks operation.
/// </summary>
public sealed record DescribeTasksOperationRequest
{
    public required XAmzTargetDescribeTasks XAmzTarget { get; init; }
}
