using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi>
{
    private XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi AmazonEc2ContainerServiceV20141113DeregisterTaskDefinition = new(
        "AmazonEC2ContainerServiceV20141113.DeregisterTaskDefinition");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeregisterTaskDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeregisterTaskDefinition => onAmazonEc2ContainerServiceV20141113DeregisterTaskDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeregisterTaskDefinition, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeregisterTaskDefinition) onAmazonEc2ContainerServiceV20141113DeregisterTaskDefinition();
        else otherwise(Value);
    }
}
