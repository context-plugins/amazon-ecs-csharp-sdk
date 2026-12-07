using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeClusters>))]
public sealed class XAmzTargetDescribeClusters : OpenStringEnum<XAmzTargetDescribeClusters>
{
    private XAmzTargetDescribeClusters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeClusters AmazonEc2ContainerServiceV20141113DescribeClusters = new(
        "AmazonEC2ContainerServiceV20141113.DescribeClusters");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeClusters,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeClusters => onAmazonEc2ContainerServiceV20141113DescribeClusters(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeClusters, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeClusters) onAmazonEc2ContainerServiceV20141113DescribeClusters();
        else otherwise(Value);
    }
}
