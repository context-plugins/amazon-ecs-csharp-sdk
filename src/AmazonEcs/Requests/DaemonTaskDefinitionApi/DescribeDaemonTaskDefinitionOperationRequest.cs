using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.DaemonTaskDefinitionApi;

/// <summary>
/// The inputs of the DescribeDaemonTaskDefinition operation.
/// </summary>
public sealed record DescribeDaemonTaskDefinitionOperationRequest
{
    public required XAmzTargetDescribeDaemonTaskDefinition XAmzTarget { get; init; }
}
