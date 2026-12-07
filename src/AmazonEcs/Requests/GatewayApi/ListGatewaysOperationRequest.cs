using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.GatewayApi;

/// <summary>
/// The inputs of the ListGateways operation.
/// </summary>
public sealed record ListGatewaysOperationRequest
{
    public required XAmzTargetListGateways XAmzTarget { get; init; }
}
