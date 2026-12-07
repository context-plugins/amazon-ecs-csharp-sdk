using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.ExpressGatewayService;

/// <summary>
/// The inputs of the CreateExpressGatewayService operation.
/// </summary>
public sealed record CreateExpressGatewayServiceOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi XAmzTarget { get; init; }
}
