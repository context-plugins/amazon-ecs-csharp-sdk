using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopServiceDeployment>))]
public sealed class XAmzTargetStopServiceDeployment : OpenStringEnum<XAmzTargetStopServiceDeployment>
{
    private XAmzTargetStopServiceDeployment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopServiceDeployment AmazonEc2ContainerServiceV20141113StopServiceDeployment = new(
        "AmazonEC2ContainerServiceV20141113.StopServiceDeployment");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113StopServiceDeployment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113StopServiceDeployment => onAmazonEc2ContainerServiceV20141113StopServiceDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113StopServiceDeployment, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113StopServiceDeployment) onAmazonEc2ContainerServiceV20141113StopServiceDeployment();
        else otherwise(Value);
    }
}
