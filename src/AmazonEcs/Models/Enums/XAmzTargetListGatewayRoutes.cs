using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGatewayRoutes>))]
public sealed class XAmzTargetListGatewayRoutes : OpenStringEnum<XAmzTargetListGatewayRoutes>
{
    private XAmzTargetListGatewayRoutes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGatewayRoutes AmazonEc2ContainerServiceV20141113ListGatewayRoutes = new(
        "AmazonEC2ContainerServiceV20141113.ListGatewayRoutes");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListGatewayRoutes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListGatewayRoutes => onAmazonEc2ContainerServiceV20141113ListGatewayRoutes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListGatewayRoutes, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListGatewayRoutes) onAmazonEc2ContainerServiceV20141113ListGatewayRoutes();
        else otherwise(Value);
    }
}
