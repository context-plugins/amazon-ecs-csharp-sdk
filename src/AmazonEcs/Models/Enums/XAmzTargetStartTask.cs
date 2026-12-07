using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartTask>))]
public sealed class XAmzTargetStartTask : OpenStringEnum<XAmzTargetStartTask>
{
    private XAmzTargetStartTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartTask AmazonEc2ContainerServiceV20141113StartTask = new(
        "AmazonEC2ContainerServiceV20141113.StartTask");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113StartTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113StartTask => onAmazonEc2ContainerServiceV20141113StartTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113StartTask, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113StartTask) onAmazonEc2ContainerServiceV20141113StartTask();
        else otherwise(Value);
    }
}
