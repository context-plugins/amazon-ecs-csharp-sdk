using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCapacityProvider>))]
public sealed class XAmzTargetCreateCapacityProvider : OpenStringEnum<XAmzTargetCreateCapacityProvider>
{
    private XAmzTargetCreateCapacityProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCapacityProvider AmazonEc2ContainerServiceV20141113CreateCapacityProvider = new(
        "AmazonEC2ContainerServiceV20141113.CreateCapacityProvider");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113CreateCapacityProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113CreateCapacityProvider => onAmazonEc2ContainerServiceV20141113CreateCapacityProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113CreateCapacityProvider, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113CreateCapacityProvider) onAmazonEc2ContainerServiceV20141113CreateCapacityProvider();
        else otherwise(Value);
    }
}
