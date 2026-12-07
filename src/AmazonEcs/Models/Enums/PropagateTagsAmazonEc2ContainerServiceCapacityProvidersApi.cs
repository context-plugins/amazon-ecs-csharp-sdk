using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Determines whether tags from the capacity provider are automatically applied to Amazon ECS Managed Instances. This helps with cost allocation and resource management by ensuring consistent tagging across your infrastructure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsAmazonEc2ContainerServiceCapacityProvidersApi>))]
public sealed class PropagateTagsAmazonEc2ContainerServiceCapacityProvidersApi : OpenStringEnum<PropagateTagsAmazonEc2ContainerServiceCapacityProvidersApi>
{
    private PropagateTagsAmazonEc2ContainerServiceCapacityProvidersApi(string value) : base(value)
    {
    }

    public static readonly PropagateTagsAmazonEc2ContainerServiceCapacityProvidersApi CapacityProvider = new(
        "CAPACITY_PROVIDER");

    public static readonly PropagateTagsAmazonEc2ContainerServiceCapacityProvidersApi None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onCapacityProvider,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityProvider => onCapacityProvider(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityProvider, Action onNone, Action<string> otherwise)
    {
        if (this == CapacityProvider) onCapacityProvider();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
