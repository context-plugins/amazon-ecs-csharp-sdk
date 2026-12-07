using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The health status of the container. If health checks aren't configured for this container in its task definition, then it reports the health status as UNKNOWN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthStatus>))]
public sealed class HealthStatus : OpenStringEnum<HealthStatus>
{
    private HealthStatus(string value) : base(value)
    {
    }

    public static readonly HealthStatus Healthy = new("HEALTHY");

    public static readonly HealthStatus Unhealthy = new("UNHEALTHY");

    public static readonly HealthStatus Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnhealthy, Action onUnknown, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
