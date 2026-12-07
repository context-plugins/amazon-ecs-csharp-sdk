using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the ListDaemonDeployments operation.
/// </summary>
public sealed record ListDaemonDeploymentsOperationRequest
{
    public required XAmzTargetListDaemonDeployments XAmzTarget { get; init; }
}
