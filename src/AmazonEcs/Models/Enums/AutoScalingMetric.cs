using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The metric used for auto-scaling decisions. The default metric used for an Express service is CPUUtilization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoScalingMetric>))]
public sealed class AutoScalingMetric : OpenStringEnum<AutoScalingMetric>
{
    private AutoScalingMetric(string value) : base(value)
    {
    }

    public static readonly AutoScalingMetric AverageCpu = new("AVERAGE_CPU");

    public static readonly AutoScalingMetric AverageMemory = new("AVERAGE_MEMORY");

    public static readonly AutoScalingMetric RequestCountPerTarget = new("REQUEST_COUNT_PER_TARGET");

    public TResult Match<TResult>(Func<TResult> onAverageCpu,
        Func<TResult> onAverageMemory,
        Func<TResult> onRequestCountPerTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AverageCpu => onAverageCpu(),
            _ when this == AverageMemory => onAverageMemory(),
            _ when this == RequestCountPerTarget => onRequestCountPerTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onAverageCpu,
        Action onAverageMemory,
        Action onRequestCountPerTarget,
        Action<string> otherwise)
    {
        if (this == AverageCpu) onAverageCpu();
        else if (this == AverageMemory) onAverageMemory();
        else if (this == RequestCountPerTarget) onRequestCountPerTarget();
        else otherwise(Value);
    }
}
