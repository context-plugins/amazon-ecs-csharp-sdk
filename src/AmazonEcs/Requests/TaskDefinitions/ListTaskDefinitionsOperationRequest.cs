using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the ListTaskDefinitions operation.
/// </summary>
public sealed record ListTaskDefinitionsOperationRequest
{
    public required XAmzTargetListTaskDefinitions XAmzTarget { get; init; }
}
