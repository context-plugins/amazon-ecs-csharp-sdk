using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AmazonEcsAmazonElasticContainerServiceEcsApi;

/// <summary>
/// The inputs of the ListServices operation.
/// </summary>
public sealed record ListServicesOperationRequest
{
    public required XAmzTargetListServices XAmzTarget { get; init; }
}
