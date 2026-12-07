using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceDaemonApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceDaemonApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceDaemonApi>
{
    private XAmzTargetAmazonEc2ContainerServiceDaemonApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceDaemonApi AmazonEc2ContainerServiceV20141113CreateDaemon = new(
        "AmazonEC2ContainerServiceV20141113.CreateDaemon");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113CreateDaemon,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113CreateDaemon => onAmazonEc2ContainerServiceV20141113CreateDaemon(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113CreateDaemon, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113CreateDaemon) onAmazonEc2ContainerServiceV20141113CreateDaemon();
        else otherwise(Value);
    }
}
