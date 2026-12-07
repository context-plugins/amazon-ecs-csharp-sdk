using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTaskSet>))]
public sealed class XAmzTargetDeleteTaskSet : OpenStringEnum<XAmzTargetDeleteTaskSet>
{
    private XAmzTargetDeleteTaskSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTaskSet AmazonEc2ContainerServiceV20141113DeleteTaskSet = new(
        "AmazonEC2ContainerServiceV20141113.DeleteTaskSet");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteTaskSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteTaskSet => onAmazonEc2ContainerServiceV20141113DeleteTaskSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteTaskSet, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteTaskSet) onAmazonEc2ContainerServiceV20141113DeleteTaskSet();
        else otherwise(Value);
    }
}
