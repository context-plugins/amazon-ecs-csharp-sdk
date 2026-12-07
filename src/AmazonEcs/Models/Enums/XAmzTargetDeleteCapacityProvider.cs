using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCapacityProvider>))]
public sealed class XAmzTargetDeleteCapacityProvider : OpenStringEnum<XAmzTargetDeleteCapacityProvider>
{
    private XAmzTargetDeleteCapacityProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCapacityProvider AmazonEc2ContainerServiceV20141113DeleteCapacityProvider = new(
        "AmazonEC2ContainerServiceV20141113.DeleteCapacityProvider");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteCapacityProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteCapacityProvider => onAmazonEc2ContainerServiceV20141113DeleteCapacityProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteCapacityProvider, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteCapacityProvider) onAmazonEc2ContainerServiceV20141113DeleteCapacityProvider();
        else otherwise(Value);
    }
}
