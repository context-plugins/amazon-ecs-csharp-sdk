using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTaskDefinition>))]
public sealed class XAmzTargetDescribeTaskDefinition : OpenStringEnum<XAmzTargetDescribeTaskDefinition>
{
    private XAmzTargetDescribeTaskDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTaskDefinition AmazonEc2ContainerServiceV20141113DescribeTaskDefinition = new(
        "AmazonEC2ContainerServiceV20141113.DescribeTaskDefinition");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeTaskDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeTaskDefinition => onAmazonEc2ContainerServiceV20141113DescribeTaskDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeTaskDefinition, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeTaskDefinition) onAmazonEc2ContainerServiceV20141113DescribeTaskDefinition();
        else otherwise(Value);
    }
}
