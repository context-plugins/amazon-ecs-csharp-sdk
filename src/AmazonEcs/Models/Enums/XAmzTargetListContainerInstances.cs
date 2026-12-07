using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListContainerInstances>))]
public sealed class XAmzTargetListContainerInstances : OpenStringEnum<XAmzTargetListContainerInstances>
{
    private XAmzTargetListContainerInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListContainerInstances AmazonEc2ContainerServiceV20141113ListContainerInstances = new(
        "AmazonEC2ContainerServiceV20141113.ListContainerInstances");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListContainerInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListContainerInstances => onAmazonEc2ContainerServiceV20141113ListContainerInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListContainerInstances, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListContainerInstances) onAmazonEc2ContainerServiceV20141113ListContainerInstances();
        else otherwise(Value);
    }
}
