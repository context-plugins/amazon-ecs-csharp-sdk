using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeServices>))]
public sealed class XAmzTargetDescribeServices : OpenStringEnum<XAmzTargetDescribeServices>
{
    private XAmzTargetDescribeServices(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeServices AmazonEc2ContainerServiceV20141113DescribeServices = new(
        "AmazonEC2ContainerServiceV20141113.DescribeServices");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeServices,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeServices => onAmazonEc2ContainerServiceV20141113DescribeServices(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeServices, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeServices) onAmazonEc2ContainerServiceV20141113DescribeServices();
        else otherwise(Value);
    }
}
