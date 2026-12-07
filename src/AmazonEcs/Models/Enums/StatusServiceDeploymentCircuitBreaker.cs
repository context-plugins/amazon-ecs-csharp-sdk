using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The circuit breaker status. Amazon ECS is not using the circuit breaker for service deployment failures when the status is DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusServiceDeploymentCircuitBreaker>))]
public sealed class StatusServiceDeploymentCircuitBreaker : OpenStringEnum<StatusServiceDeploymentCircuitBreaker>
{
    private StatusServiceDeploymentCircuitBreaker(string value) : base(value)
    {
    }

    public static readonly StatusServiceDeploymentCircuitBreaker Triggered = new("TRIGGERED");

    public static readonly StatusServiceDeploymentCircuitBreaker Monitoring = new("MONITORING");

    public static readonly StatusServiceDeploymentCircuitBreaker MonitoringComplete = new("MONITORING_COMPLETE");

    public static readonly StatusServiceDeploymentCircuitBreaker Disabled = new("DISABLED");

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
