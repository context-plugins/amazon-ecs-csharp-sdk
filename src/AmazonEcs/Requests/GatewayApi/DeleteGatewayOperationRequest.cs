using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.GatewayApi;

/// <summary>
/// The inputs of the DeleteGateway operation.
/// </summary>
public sealed record DeleteGatewayOperationRequest
{
    public required XAmzTargetDeleteGateway XAmzTarget { get; init; }
}
