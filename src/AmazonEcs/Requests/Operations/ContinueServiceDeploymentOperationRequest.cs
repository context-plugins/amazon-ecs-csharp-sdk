using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the ContinueServiceDeployment operation.
/// </summary>
public sealed record ContinueServiceDeploymentOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceOperationsApi XAmzTarget { get; init; }
}
