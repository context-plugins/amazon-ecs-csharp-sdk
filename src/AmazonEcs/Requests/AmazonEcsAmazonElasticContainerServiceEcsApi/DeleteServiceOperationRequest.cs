using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AmazonEcsAmazonElasticContainerServiceEcsApi;

/// <summary>
/// The inputs of the DeleteService operation.
/// </summary>
public sealed record DeleteServiceOperationRequest
{
    public required XAmzTargetDeleteService XAmzTarget { get; init; }
}
