using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateServicePrimaryTaskSet>))]
public sealed class XAmzTargetUpdateServicePrimaryTaskSet : OpenStringEnum<XAmzTargetUpdateServicePrimaryTaskSet>
{
    private XAmzTargetUpdateServicePrimaryTaskSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateServicePrimaryTaskSet AmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet = new(
        "AmazonEC2ContainerServiceV20141113.UpdateServicePrimaryTaskSet");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet => onAmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet) onAmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet();
        else otherwise(Value);
    }
}
