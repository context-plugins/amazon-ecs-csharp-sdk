using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetTaskProtection>))]
public sealed class XAmzTargetGetTaskProtection : OpenStringEnum<XAmzTargetGetTaskProtection>
{
    private XAmzTargetGetTaskProtection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetTaskProtection AmazonEc2ContainerServiceV20141113GetTaskProtection = new(
        "AmazonEC2ContainerServiceV20141113.GetTaskProtection");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113GetTaskProtection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113GetTaskProtection => onAmazonEc2ContainerServiceV20141113GetTaskProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113GetTaskProtection, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113GetTaskProtection) onAmazonEc2ContainerServiceV20141113GetTaskProtection();
        else otherwise(Value);
    }
}
