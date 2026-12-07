using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of the target to attach the attribute with. This parameter is required if you use the short form ID for a resource instead of the full ARN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTypeAmazonEc2ContainerServiceAttributeApi>))]
public sealed class TargetTypeAmazonEc2ContainerServiceAttributeApi : OpenStringEnum<TargetTypeAmazonEc2ContainerServiceAttributeApi>
{
    private TargetTypeAmazonEc2ContainerServiceAttributeApi(string value) : base(value)
    {
    }

    public static readonly TargetTypeAmazonEc2ContainerServiceAttributeApi ContainerInstance = new(
        "container-instance");

    public TResult Match<TResult>(Func<TResult> onContainerInstance, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContainerInstance => onContainerInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onContainerInstance, Action<string> otherwise)
    {
        if (this == ContainerInstance) onContainerInstance();
        else otherwise(Value);
    }
}
