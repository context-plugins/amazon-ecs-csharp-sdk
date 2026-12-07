using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Identifies whether an ECS Service is an Express Service managed by ECS, or managed by the customer. The valid values are ECS and CUSTOMER
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceManagementType>))]
public sealed class ResourceManagementType : OpenStringEnum<ResourceManagementType>
{
    private ResourceManagementType(string value) : base(value)
    {
    }

    public static readonly ResourceManagementType Customer = new("CUSTOMER");

    public static readonly ResourceManagementType Ecs = new("ECS");

    public TResult Match<TResult>(Func<TResult> onCustomer, Func<TResult> onEcs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Customer => onCustomer(),
            _ when this == Ecs => onEcs(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomer, Action onEcs, Action<string> otherwise)
    {
        if (this == Customer) onCustomer();
        else if (this == Ecs) onEcs();
        else otherwise(Value);
    }
}
