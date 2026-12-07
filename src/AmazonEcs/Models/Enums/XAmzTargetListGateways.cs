using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGateways>))]
public sealed class XAmzTargetListGateways : OpenStringEnum<XAmzTargetListGateways>
{
    private XAmzTargetListGateways(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGateways AmazonEc2ContainerServiceV20141113ListGateways = new(
        "AmazonEC2ContainerServiceV20141113.ListGateways");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListGateways,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListGateways => onAmazonEc2ContainerServiceV20141113ListGateways(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListGateways, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113ListGateways) onAmazonEc2ContainerServiceV20141113ListGateways();
        else otherwise(Value);
    }
}
