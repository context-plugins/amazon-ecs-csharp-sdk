using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Tasks;

/// <summary>
/// The inputs of the ListTasks operation.
/// </summary>
public sealed record ListTasksOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceTasksApi XAmzTarget { get; init; }
}
