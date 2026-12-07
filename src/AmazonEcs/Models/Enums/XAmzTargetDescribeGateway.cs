using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGateway>))]
public sealed class XAmzTargetDescribeGateway : OpenStringEnum<XAmzTargetDescribeGateway>
{
    private XAmzTargetDescribeGateway(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGateway AmazonEc2ContainerServiceV20141113DescribeGateway = new(
        "AmazonEC2ContainerServiceV20141113.DescribeGateway");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeGateway => onAmazonEc2ContainerServiceV20141113DescribeGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeGateway, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeGateway) onAmazonEc2ContainerServiceV20141113DescribeGateway();
        else otherwise(Value);
    }
}
