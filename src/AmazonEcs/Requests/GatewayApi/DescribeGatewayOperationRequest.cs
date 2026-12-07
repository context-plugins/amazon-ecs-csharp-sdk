using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.GatewayApi;

/// <summary>
/// The inputs of the DescribeGateway operation.
/// </summary>
public sealed record DescribeGatewayOperationRequest
{
    public required XAmzTargetDescribeGateway XAmzTarget { get; init; }
}
