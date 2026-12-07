using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateContainerAgent>))]
public sealed class XAmzTargetUpdateContainerAgent : OpenStringEnum<XAmzTargetUpdateContainerAgent>
{
    private XAmzTargetUpdateContainerAgent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateContainerAgent AmazonEc2ContainerServiceV20141113UpdateContainerAgent = new(
        "AmazonEC2ContainerServiceV20141113.UpdateContainerAgent");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateContainerAgent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateContainerAgent => onAmazonEc2ContainerServiceV20141113UpdateContainerAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateContainerAgent, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateContainerAgent) onAmazonEc2ContainerServiceV20141113UpdateContainerAgent();
        else otherwise(Value);
    }
}
