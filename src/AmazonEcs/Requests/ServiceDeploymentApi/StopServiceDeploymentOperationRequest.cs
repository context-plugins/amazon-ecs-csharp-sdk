using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ServiceDeploymentApi;

/// <summary>
/// The inputs of the StopServiceDeployment operation.
/// </summary>
public sealed record StopServiceDeploymentOperationRequest
{
    public required XAmzTargetStopServiceDeployment XAmzTarget { get; init; }
}
