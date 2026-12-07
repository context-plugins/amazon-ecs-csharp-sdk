using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeGatewayRoute operation.
/// </summary>
public sealed record DescribeGatewayRouteOperationRequest
{
    public required XAmzTargetDescribeGatewayRoute XAmzTarget { get; init; }
}
