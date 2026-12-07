using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the DescribeTaskDefinition operation.
/// </summary>
public sealed record DescribeTaskDefinitionOperationRequest
{
    public required XAmzTargetDescribeTaskDefinition XAmzTarget { get; init; }
}
