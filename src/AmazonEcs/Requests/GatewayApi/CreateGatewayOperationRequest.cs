using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.GatewayApi;

/// <summary>
/// The inputs of the CreateGateway operation.
/// </summary>
public sealed record CreateGatewayOperationRequest
{
    public required XAmzTargetCreateGateway XAmzTarget { get; init; }
}
