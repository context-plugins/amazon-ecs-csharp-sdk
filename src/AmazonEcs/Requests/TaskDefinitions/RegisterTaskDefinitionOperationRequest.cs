using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the RegisterTaskDefinition operation.
/// </summary>
public sealed record RegisterTaskDefinitionOperationRequest
{
    public required XAmzTargetRegisterTaskDefinition XAmzTarget { get; init; }
}
