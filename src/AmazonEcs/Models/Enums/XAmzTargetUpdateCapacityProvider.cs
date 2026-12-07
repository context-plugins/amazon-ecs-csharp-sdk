using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCapacityProvider>))]
public sealed class XAmzTargetUpdateCapacityProvider : OpenStringEnum<XAmzTargetUpdateCapacityProvider>
{
    private XAmzTargetUpdateCapacityProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCapacityProvider AmazonEc2ContainerServiceV20141113UpdateCapacityProvider = new(
        "AmazonEC2ContainerServiceV20141113.UpdateCapacityProvider");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateCapacityProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateCapacityProvider => onAmazonEc2ContainerServiceV20141113UpdateCapacityProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateCapacityProvider, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateCapacityProvider) onAmazonEc2ContainerServiceV20141113UpdateCapacityProvider();
        else otherwise(Value);
    }
}
