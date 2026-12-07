using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRunTask>))]
public sealed class XAmzTargetRunTask : OpenStringEnum<XAmzTargetRunTask>
{
    private XAmzTargetRunTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRunTask AmazonEc2ContainerServiceV20141113RunTask = new(
        "AmazonEC2ContainerServiceV20141113.RunTask");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113RunTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonEc2ContainerServiceV20141113RunTask => onAmazonEc2ContainerServiceV20141113RunTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113RunTask, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113RunTask) onAmazonEc2ContainerServiceV20141113RunTask();
        else otherwise(Value);
    }
}
