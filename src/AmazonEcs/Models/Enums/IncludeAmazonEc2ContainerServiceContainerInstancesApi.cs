using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncludeAmazonEc2ContainerServiceContainerInstancesApi>))]
public sealed class IncludeAmazonEc2ContainerServiceContainerInstancesApi : OpenStringEnum<IncludeAmazonEc2ContainerServiceContainerInstancesApi>
{
    private IncludeAmazonEc2ContainerServiceContainerInstancesApi(string value) : base(value)
    {
    }

    public static readonly IncludeAmazonEc2ContainerServiceContainerInstancesApi Tags = new("TAGS");

    public static readonly IncludeAmazonEc2ContainerServiceContainerInstancesApi ContainerInstanceHealth = new(
        "CONTAINER_INSTANCE_HEALTH");

    public TResult Match<TResult>(Func<TResult> onTags,
        Func<TResult> onContainerInstanceHealth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tags => onTags(),
            _ when this == ContainerInstanceHealth => onContainerInstanceHealth(),
            _ => otherwise(Value)
        };

    public void Match(Action onTags, Action onContainerInstanceHealth, Action<string> otherwise)
    {
        if (this == Tags) onTags();
        else if (this == ContainerInstanceHealth) onContainerInstanceHealth();
        else otherwise(Value);
    }
}
