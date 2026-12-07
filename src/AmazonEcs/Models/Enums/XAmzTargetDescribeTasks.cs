using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTasks>))]
public sealed class XAmzTargetDescribeTasks : OpenStringEnum<XAmzTargetDescribeTasks>
{
    private XAmzTargetDescribeTasks(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTasks AmazonEc2ContainerServiceV20141113DescribeTasks = new(
        "AmazonEC2ContainerServiceV20141113.DescribeTasks");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeTasks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeTasks => onAmazonEc2ContainerServiceV20141113DescribeTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeTasks, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeTasks) onAmazonEc2ContainerServiceV20141113DescribeTasks();
        else otherwise(Value);
    }
}
