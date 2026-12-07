using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the security group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusManagedSecurityGroup>))]
public sealed class StatusManagedSecurityGroup : OpenStringEnum<StatusManagedSecurityGroup>
{
    private StatusManagedSecurityGroup(string value) : base(value)
    {
    }

    public static readonly StatusManagedSecurityGroup Provisioning = new("PROVISIONING");

    public static readonly StatusManagedSecurityGroup Active = new("ACTIVE");

    public static readonly StatusManagedSecurityGroup Deprovisioning = new("DEPROVISIONING");

    public static readonly StatusManagedSecurityGroup Deleted = new("DELETED");

    public static readonly StatusManagedSecurityGroup Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onProvisioning,
        Func<TResult> onActive,
        Func<TResult> onDeprovisioning,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioning => onProvisioning(),
            _ when this == Active => onActive(),
            _ when this == Deprovisioning => onDeprovisioning(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioning,
        Action onActive,
        Action onDeprovisioning,
        Action onDeleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Provisioning) onProvisioning();
        else if (this == Active) onActive();
        else if (this == Deprovisioning) onDeprovisioning();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
