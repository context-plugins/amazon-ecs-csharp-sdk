using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterContainerInstance>))]
public sealed class XAmzTargetRegisterContainerInstance : OpenStringEnum<XAmzTargetRegisterContainerInstance>
{
    private XAmzTargetRegisterContainerInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterContainerInstance AmazonEc2ContainerServiceV20141113RegisterContainerInstance = new(
        "AmazonEC2ContainerServiceV20141113.RegisterContainerInstance");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113RegisterContainerInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113RegisterContainerInstance => onAmazonEc2ContainerServiceV20141113RegisterContainerInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113RegisterContainerInstance, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113RegisterContainerInstance) onAmazonEc2ContainerServiceV20141113RegisterContainerInstance();
        else otherwise(Value);
    }
}
