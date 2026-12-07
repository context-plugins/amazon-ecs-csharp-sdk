using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTaskDefinitions>))]
public sealed class XAmzTargetDeleteTaskDefinitions : OpenStringEnum<XAmzTargetDeleteTaskDefinitions>
{
    private XAmzTargetDeleteTaskDefinitions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTaskDefinitions AmazonEc2ContainerServiceV20141113DeleteTaskDefinitions = new(
        "AmazonEC2ContainerServiceV20141113.DeleteTaskDefinitions");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteTaskDefinitions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteTaskDefinitions => onAmazonEc2ContainerServiceV20141113DeleteTaskDefinitions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteTaskDefinitions, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteTaskDefinitions) onAmazonEc2ContainerServiceV20141113DeleteTaskDefinitions();
        else otherwise(Value);
    }
}
