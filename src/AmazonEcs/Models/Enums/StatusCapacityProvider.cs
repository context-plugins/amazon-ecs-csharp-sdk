using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The current status of the capacity provider. Only capacity providers in an ACTIVE state can be used in a cluster. When a capacity provider is successfully deleted, it has an INACTIVE status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCapacityProvider>))]
public sealed class StatusCapacityProvider : OpenStringEnum<StatusCapacityProvider>
{
    private StatusCapacityProvider(string value) : base(value)
    {
    }

    public static readonly StatusCapacityProvider Provisioning = new("PROVISIONING");

    public static readonly StatusCapacityProvider Active = new("ACTIVE");

    public static readonly StatusCapacityProvider Deprovisioning = new("DEPROVISIONING");

    public static readonly StatusCapacityProvider Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onProvisioning,
        Func<TResult> onActive,
        Func<TResult> onDeprovisioning,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioning => onProvisioning(),
            _ when this == Active => onActive(),
            _ when this == Deprovisioning => onDeprovisioning(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioning,
        Action onActive,
        Action onDeprovisioning,
        Action onInactive,
        Action<string> otherwise)
    {
        if (this == Provisioning) onProvisioning();
        else if (this == Active) onActive();
        else if (this == Deprovisioning) onDeprovisioning();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
