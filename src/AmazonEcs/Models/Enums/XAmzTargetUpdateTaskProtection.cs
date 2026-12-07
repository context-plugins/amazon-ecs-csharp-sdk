using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTaskProtection>))]
public sealed class XAmzTargetUpdateTaskProtection : OpenStringEnum<XAmzTargetUpdateTaskProtection>
{
    private XAmzTargetUpdateTaskProtection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTaskProtection AmazonEc2ContainerServiceV20141113UpdateTaskProtection = new(
        "AmazonEC2ContainerServiceV20141113.UpdateTaskProtection");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateTaskProtection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateTaskProtection => onAmazonEc2ContainerServiceV20141113UpdateTaskProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateTaskProtection, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateTaskProtection) onAmazonEc2ContainerServiceV20141113UpdateTaskProtection();
        else otherwise(Value);
    }
}
