using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The health status for the task. It's determined by the health of the essential containers in the task. If all essential containers in the task are reporting as HEALTHY, the task status also reports as HEALTHY. If any essential containers in the task are reporting as UNHEALTHY or UNKNOWN, the task status also reports as UNHEALTHY or UNKNOWN. The Amazon ECS container agent doesn't monitor or report on Docker health checks that are embedded in a container image and not specified in the container definition. For example, this includes those specified in a parent image or from the image's Dockerfil
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthStatusTask>))]
public sealed class HealthStatusTask : OpenStringEnum<HealthStatusTask>
{
    private HealthStatusTask(string value) : base(value)
    {
    }

    public static readonly HealthStatusTask Healthy = new("HEALTHY");

    public static readonly HealthStatusTask Unhealthy = new("UNHEALTHY");

    public static readonly HealthStatusTask Unknown = new("UNKNOWN");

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
