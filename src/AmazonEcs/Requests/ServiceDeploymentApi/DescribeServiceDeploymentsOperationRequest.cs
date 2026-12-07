using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ServiceDeploymentApi;

/// <summary>
/// The inputs of the DescribeServiceDeployments operation.
/// </summary>
public sealed record DescribeServiceDeploymentsOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi XAmzTarget { get; init; }
}
