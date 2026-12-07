using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterTaskDefinition>))]
public sealed class XAmzTargetRegisterTaskDefinition : OpenStringEnum<XAmzTargetRegisterTaskDefinition>
{
    private XAmzTargetRegisterTaskDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterTaskDefinition AmazonEc2ContainerServiceV20141113RegisterTaskDefinition = new(
        "AmazonEC2ContainerServiceV20141113.RegisterTaskDefinition");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113RegisterTaskDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113RegisterTaskDefinition => onAmazonEc2ContainerServiceV20141113RegisterTaskDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113RegisterTaskDefinition, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113RegisterTaskDefinition) onAmazonEc2ContainerServiceV20141113RegisterTaskDefinition();
        else otherwise(Value);
    }
}
