using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ExpressGatewayService;

/// <summary>
/// The inputs of the DescribeExpressGatewayService operation.
/// </summary>
public sealed record DescribeExpressGatewayServiceOperationRequest
{
    public required XAmzTargetDescribeExpressGatewayService XAmzTarget { get; init; }
}
