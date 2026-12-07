using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopTask>))]
public sealed class XAmzTargetStopTask : OpenStringEnum<XAmzTargetStopTask>
{
    private XAmzTargetStopTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopTask AmazonEc2ContainerServiceV20141113StopTask = new(
        "AmazonEC2ContainerServiceV20141113.StopTask");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113StopTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonEc2ContainerServiceV20141113StopTask => onAmazonEc2ContainerServiceV20141113StopTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113StopTask, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113StopTask) onAmazonEc2ContainerServiceV20141113StopTask();
        else otherwise(Value);
    }
}
