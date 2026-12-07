using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeGatewayResources operation.
/// </summary>
public sealed record DescribeGatewayResourcesOperationRequest
{
    public required XAmzTargetDescribeGatewayResources XAmzTarget { get; init; }
}
