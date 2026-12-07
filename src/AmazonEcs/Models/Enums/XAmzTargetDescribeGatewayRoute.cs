using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGatewayRoute>))]
public sealed class XAmzTargetDescribeGatewayRoute : OpenStringEnum<XAmzTargetDescribeGatewayRoute>
{
    private XAmzTargetDescribeGatewayRoute(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGatewayRoute AmazonEc2ContainerServiceV20141113DescribeGatewayRoute = new(
        "AmazonEC2ContainerServiceV20141113.DescribeGatewayRoute");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeGatewayRoute,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeGatewayRoute => onAmazonEc2ContainerServiceV20141113DescribeGatewayRoute(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeGatewayRoute, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeGatewayRoute) onAmazonEc2ContainerServiceV20141113DescribeGatewayRoute();
        else otherwise(Value);
    }
}
