using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeContainerInstances>))]
public sealed class XAmzTargetDescribeContainerInstances : OpenStringEnum<XAmzTargetDescribeContainerInstances>
{
    private XAmzTargetDescribeContainerInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeContainerInstances AmazonEc2ContainerServiceV20141113DescribeContainerInstances = new(
        "AmazonEC2ContainerServiceV20141113.DescribeContainerInstances");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeContainerInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeContainerInstances => onAmazonEc2ContainerServiceV20141113DescribeContainerInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeContainerInstances, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeContainerInstances) onAmazonEc2ContainerServiceV20141113DescribeContainerInstances();
        else otherwise(Value);
    }
}
