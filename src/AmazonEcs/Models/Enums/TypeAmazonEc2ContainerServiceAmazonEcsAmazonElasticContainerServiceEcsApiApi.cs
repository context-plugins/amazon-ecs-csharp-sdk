using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Determines how Amazon ECS uses value to calculate the failure threshold. For the percentage types (BOUNDED_PERCENT and UNBOUNDED_PERCENT), Amazon ECS multiplies value by the latest service desired count. For COUNT, Amazon ECS uses value directly as the threshold. The default is BOUNDED_PERCENT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi>))]
public sealed class TypeAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi : OpenStringEnum<TypeAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi>
{
    private TypeAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi Count = new(
        "COUNT");

    public static readonly TypeAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi BoundedPercent = new(
        "BOUNDED_PERCENT");

    public static readonly TypeAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi UnboundedPercent = new(
        "UNBOUNDED_PERCENT");

    public TResult Match<TResult>(Func<TResult> onCount,
        Func<TResult> onBoundedPercent,
        Func<TResult> onUnboundedPercent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Count => onCount(),
            _ when this == BoundedPercent => onBoundedPercent(),
            _ when this == UnboundedPercent => onUnboundedPercent(),
            _ => otherwise(Value)
        };

    public void Match(Action onCount, Action onBoundedPercent, Action onUnboundedPercent, Action<string> otherwise)
    {
        if (this == Count) onCount();
        else if (this == BoundedPercent) onBoundedPercent();
        else if (this == UnboundedPercent) onUnboundedPercent();
        else otherwise(Value);
    }
}
