using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGatewayResources>))]
public sealed class XAmzTargetDescribeGatewayResources : OpenStringEnum<XAmzTargetDescribeGatewayResources>
{
    private XAmzTargetDescribeGatewayResources(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGatewayResources AmazonEc2ContainerServiceV20141113DescribeGatewayResources = new(
        "AmazonEC2ContainerServiceV20141113.DescribeGatewayResources");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeGatewayResources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeGatewayResources => onAmazonEc2ContainerServiceV20141113DescribeGatewayResources(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeGatewayResources, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeGatewayResources) onAmazonEc2ContainerServiceV20141113DescribeGatewayResources();
        else otherwise(Value);
    }
}
