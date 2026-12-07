using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Indicates whether to include burstable performance instance types (T2, T3, T3a, T4g). Set to included to allow burstable instances, excluded to exclude them, or required to use only burstable instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BurstablePerformance>))]
public sealed class BurstablePerformance : OpenStringEnum<BurstablePerformance>
{
    private BurstablePerformance(string value) : base(value)
    {
    }

    public static readonly BurstablePerformance Included = new("included");

    public static readonly BurstablePerformance Required = new("required");

    public static readonly BurstablePerformance Excluded = new("excluded");

    public TResult Match<TResult>(Func<TResult> onIncluded,
        Func<TResult> onRequired,
        Func<TResult> onExcluded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Included => onIncluded(),
            _ when this == Required => onRequired(),
            _ when this == Excluded => onExcluded(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncluded, Action onRequired, Action onExcluded, Action<string> otherwise)
    {
        if (this == Included) onIncluded();
        else if (this == Required) onRequired();
        else if (this == Excluded) onExcluded();
        else otherwise(Value);
    }
}
