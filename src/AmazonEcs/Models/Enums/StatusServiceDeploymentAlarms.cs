using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the alarms check. Amazon ECS is not using alarms for service deployment failures when the status is DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusServiceDeploymentAlarms>))]
public sealed class StatusServiceDeploymentAlarms : OpenStringEnum<StatusServiceDeploymentAlarms>
{
    private StatusServiceDeploymentAlarms(string value) : base(value)
    {
    }

    public static readonly StatusServiceDeploymentAlarms Triggered = new("TRIGGERED");

    public static readonly StatusServiceDeploymentAlarms Monitoring = new("MONITORING");

    public static readonly StatusServiceDeploymentAlarms MonitoringComplete = new("MONITORING_COMPLETE");

    public static readonly StatusServiceDeploymentAlarms Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onTriggered,
        Func<TResult> onMonitoring,
        Func<TResult> onMonitoringComplete,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Triggered => onTriggered(),
            _ when this == Monitoring => onMonitoring(),
            _ when this == MonitoringComplete => onMonitoringComplete(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onTriggered,
        Action onMonitoring,
        Action onMonitoringComplete,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Triggered) onTriggered();
        else if (this == Monitoring) onMonitoring();
        else if (this == MonitoringComplete) onMonitoringComplete();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
