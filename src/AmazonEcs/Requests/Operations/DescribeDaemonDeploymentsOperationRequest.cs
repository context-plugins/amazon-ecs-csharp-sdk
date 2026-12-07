using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDaemonDeployments operation.
/// </summary>
public sealed record DescribeDaemonDeploymentsOperationRequest
{
    public required XAmzTargetDescribeDaemonDeployments XAmzTarget { get; init; }
}
