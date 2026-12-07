using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.DaemonTaskDefinitionApi;

/// <summary>
/// The inputs of the ListDaemonTaskDefinitions operation.
/// </summary>
public sealed record ListDaemonTaskDefinitionsOperationRequest
{
    public required XAmzTargetListDaemonTaskDefinitions XAmzTarget { get; init; }
}
