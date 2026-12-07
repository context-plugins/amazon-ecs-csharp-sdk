using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ServiceDeploymentApi;

/// <summary>
/// The inputs of the ListServiceDeployments operation.
/// </summary>
public sealed record ListServiceDeploymentsOperationRequest
{
    public required XAmzTargetListServiceDeployments XAmzTarget { get; init; }
}
