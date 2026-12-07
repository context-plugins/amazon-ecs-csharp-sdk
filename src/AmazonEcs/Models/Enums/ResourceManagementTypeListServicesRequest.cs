using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The resourceManagementType type to use when filtering the ListServices results.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceManagementTypeListServicesRequest>))]
public sealed class ResourceManagementTypeListServicesRequest : OpenStringEnum<ResourceManagementTypeListServicesRequest>
{
    private ResourceManagementTypeListServicesRequest(string value) : base(value)
    {
    }

    public static readonly ResourceManagementTypeListServicesRequest Customer = new("CUSTOMER");

    public static readonly ResourceManagementTypeListServicesRequest Ecs = new("ECS");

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
