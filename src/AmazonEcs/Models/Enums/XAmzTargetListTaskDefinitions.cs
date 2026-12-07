using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTaskDefinitions>))]
public sealed class XAmzTargetListTaskDefinitions : OpenStringEnum<XAmzTargetListTaskDefinitions>
{
    private XAmzTargetListTaskDefinitions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTaskDefinitions AmazonEc2ContainerServiceV20141113ListTaskDefinitions = new(
        "AmazonEC2ContainerServiceV20141113.ListTaskDefinitions");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListTaskDefinitions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListTaskDefinitions => onAmazonEc2ContainerServiceV20141113ListTaskDefinitions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListTaskDefinitions, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListTaskDefinitions) onAmazonEc2ContainerServiceV20141113ListTaskDefinitions();
        else otherwise(Value);
    }
}
