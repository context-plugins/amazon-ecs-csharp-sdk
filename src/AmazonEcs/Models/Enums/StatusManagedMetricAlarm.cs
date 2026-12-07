using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the CloudWatch metric alarm.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusManagedMetricAlarm>))]
public sealed class StatusManagedMetricAlarm : OpenStringEnum<StatusManagedMetricAlarm>
{
    private StatusManagedMetricAlarm(string value) : base(value)
    {
    }

    public static readonly StatusManagedMetricAlarm Provisioning = new("PROVISIONING");

    public static readonly StatusManagedMetricAlarm Active = new("ACTIVE");

    public static readonly StatusManagedMetricAlarm Deprovisioning = new("DEPROVISIONING");

    public static readonly StatusManagedMetricAlarm Deleted = new("DELETED");

    public static readonly StatusManagedMetricAlarm Failed = new("FAILED");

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
