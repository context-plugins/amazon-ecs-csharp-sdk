using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AmazonEcsAmazonElasticContainerServiceEcsApi;

/// <summary>
/// The inputs of the CreateService operation.
/// </summary>
public sealed record CreateServiceOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi XAmzTarget { get; init; }
}
