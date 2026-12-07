using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi>
{
    private XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi AmazonEc2ContainerServiceV20141113DeregisterContainerInstance = new(
        "AmazonEC2ContainerServiceV20141113.DeregisterContainerInstance");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeregisterContainerInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeregisterContainerInstance => onAmazonEc2ContainerServiceV20141113DeregisterContainerInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeregisterContainerInstance, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeregisterContainerInstance) onAmazonEc2ContainerServiceV20141113DeregisterContainerInstance();
        else otherwise(Value);
    }
}
