using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTaskSets>))]
public sealed class XAmzTargetDescribeTaskSets : OpenStringEnum<XAmzTargetDescribeTaskSets>
{
    private XAmzTargetDescribeTaskSets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTaskSets AmazonEc2ContainerServiceV20141113DescribeTaskSets = new(
        "AmazonEC2ContainerServiceV20141113.DescribeTaskSets");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeTaskSets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeTaskSets => onAmazonEc2ContainerServiceV20141113DescribeTaskSets(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeTaskSets, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeTaskSets) onAmazonEc2ContainerServiceV20141113DescribeTaskSets();
        else otherwise(Value);
    }
}
