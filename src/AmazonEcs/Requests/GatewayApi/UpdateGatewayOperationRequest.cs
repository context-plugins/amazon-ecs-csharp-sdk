using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.GatewayApi;

/// <summary>
/// The inputs of the UpdateGateway operation.
/// </summary>
public sealed record UpdateGatewayOperationRequest
{
    public required XAmzTargetUpdateGateway XAmzTarget { get; init; }
}
