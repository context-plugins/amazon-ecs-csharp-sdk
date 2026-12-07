using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceTaskSetApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceTaskSetApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceTaskSetApi>
{
    private XAmzTargetAmazonEc2ContainerServiceTaskSetApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceTaskSetApi AmazonEc2ContainerServiceV20141113CreateTaskSet = new(
        "AmazonEC2ContainerServiceV20141113.CreateTaskSet");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113CreateTaskSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113CreateTaskSet => onAmazonEc2ContainerServiceV20141113CreateTaskSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113CreateTaskSet, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113CreateTaskSet) onAmazonEc2ContainerServiceV20141113CreateTaskSet();
        else otherwise(Value);
    }
}
