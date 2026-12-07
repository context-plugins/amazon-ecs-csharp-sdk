using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the DeleteTaskDefinitions operation.
/// </summary>
public sealed record DeleteTaskDefinitionsOperationRequest
{
    public required XAmzTargetDeleteTaskDefinitions XAmzTarget { get; init; }
}
