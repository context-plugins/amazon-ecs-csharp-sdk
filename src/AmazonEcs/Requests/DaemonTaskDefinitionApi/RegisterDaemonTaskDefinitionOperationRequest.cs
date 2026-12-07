using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.DaemonTaskDefinitionApi;

/// <summary>
/// The inputs of the RegisterDaemonTaskDefinition operation.
/// </summary>
public sealed record RegisterDaemonTaskDefinitionOperationRequest
{
    public required XAmzTargetRegisterDaemonTaskDefinition XAmzTarget { get; init; }
}
