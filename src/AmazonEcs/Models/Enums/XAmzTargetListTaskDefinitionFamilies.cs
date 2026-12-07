using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTaskDefinitionFamilies>))]
public sealed class XAmzTargetListTaskDefinitionFamilies : OpenStringEnum<XAmzTargetListTaskDefinitionFamilies>
{
    private XAmzTargetListTaskDefinitionFamilies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTaskDefinitionFamilies AmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies = new(
        "AmazonEC2ContainerServiceV20141113.ListTaskDefinitionFamilies");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies => onAmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies) onAmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies();
        else otherwise(Value);
    }
}
