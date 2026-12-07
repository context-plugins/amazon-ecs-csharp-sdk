using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.TaskDefinitions;

/// <summary>
/// The inputs of the DeregisterTaskDefinition operation.
/// </summary>
public sealed record DeregisterTaskDefinitionOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi XAmzTarget { get; init; }
}
