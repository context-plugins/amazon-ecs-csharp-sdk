using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.DaemonTaskDefinitionApi;

/// <summary>
/// The inputs of the DeleteDaemonTaskDefinition operation.
/// </summary>
public sealed record DeleteDaemonTaskDefinitionOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi XAmzTarget { get; init; }
}
