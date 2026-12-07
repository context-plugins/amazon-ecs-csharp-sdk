using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateContainerInstancesState>))]
public sealed class XAmzTargetUpdateContainerInstancesState : OpenStringEnum<XAmzTargetUpdateContainerInstancesState>
{
    private XAmzTargetUpdateContainerInstancesState(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateContainerInstancesState AmazonEc2ContainerServiceV20141113UpdateContainerInstancesState = new(
        "AmazonEC2ContainerServiceV20141113.UpdateContainerInstancesState");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateContainerInstancesState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateContainerInstancesState => onAmazonEc2ContainerServiceV20141113UpdateContainerInstancesState(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateContainerInstancesState,
        Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateContainerInstancesState) onAmazonEc2ContainerServiceV20141113UpdateContainerInstancesState();
        else otherwise(Value);
    }
}
