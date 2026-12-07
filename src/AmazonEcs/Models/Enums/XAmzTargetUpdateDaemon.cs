using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDaemon>))]
public sealed class XAmzTargetUpdateDaemon : OpenStringEnum<XAmzTargetUpdateDaemon>
{
    private XAmzTargetUpdateDaemon(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDaemon AmazonEc2ContainerServiceV20141113UpdateDaemon = new(
        "AmazonEC2ContainerServiceV20141113.UpdateDaemon");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateDaemon,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateDaemon => onAmazonEc2ContainerServiceV20141113UpdateDaemon(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateDaemon, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113UpdateDaemon) onAmazonEc2ContainerServiceV20141113UpdateDaemon();
        else otherwise(Value);
    }
}
