using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTaskSet>))]
public sealed class XAmzTargetUpdateTaskSet : OpenStringEnum<XAmzTargetUpdateTaskSet>
{
    private XAmzTargetUpdateTaskSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTaskSet AmazonEc2ContainerServiceV20141113UpdateTaskSet = new(
        "AmazonEC2ContainerServiceV20141113.UpdateTaskSet");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateTaskSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateTaskSet => onAmazonEc2ContainerServiceV20141113UpdateTaskSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateTaskSet, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateTaskSet) onAmazonEc2ContainerServiceV20141113UpdateTaskSet();
        else otherwise(Value);
    }
}
