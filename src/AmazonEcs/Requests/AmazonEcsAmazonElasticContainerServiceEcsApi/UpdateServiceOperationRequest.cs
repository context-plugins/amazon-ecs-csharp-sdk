using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AmazonEcsAmazonElasticContainerServiceEcsApi;

/// <summary>
/// The inputs of the UpdateService operation.
/// </summary>
public sealed record UpdateServiceOperationRequest
{
    public required XAmzTargetUpdateService XAmzTarget { get; init; }
}
