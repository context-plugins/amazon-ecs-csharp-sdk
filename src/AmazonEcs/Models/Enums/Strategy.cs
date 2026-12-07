using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The deployment strategy for the service. Choose from these valid values: ROLLING - When you create a service which uses the rolling update (ROLLING) deployment strategy, the Amazon ECS service scheduler replaces the currently running tasks with new tasks. The number of tasks that Amazon ECS adds or removes from the service during a rolling update is controlled by the service deployment configuration. BLUE_GREEN - A blue/green deployment strategy (BLUE_GREEN) is a release methodology that reduces downtime and risk by running two identical production environments called blue and green. With Amaz
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Strategy>))]
public sealed class Strategy : OpenStringEnum<Strategy>
{
    private Strategy(string value) : base(value)
    {
    }

    public static readonly Strategy Rolling = new("ROLLING");

    public static readonly Strategy BlueGreen = new("BLUE_GREEN");

    public static readonly Strategy Linear = new("LINEAR");

    public static readonly Strategy Canary = new("CANARY");

    public TResult Match<TResult>(Func<TResult> onRolling,
        Func<TResult> onBlueGreen,
        Func<TResult> onLinear,
        Func<TResult> onCanary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rolling => onRolling(),
            _ when this == BlueGreen => onBlueGreen(),
            _ when this == Linear => onLinear(),
            _ when this == Canary => onCanary(),
            _ => otherwise(Value)
        };

    public void Match(Action onRolling, Action onBlueGreen, Action onLinear, Action onCanary, Action<string> otherwise)
    {
        if (this == Rolling) onRolling();
        else if (this == BlueGreen) onBlueGreen();
        else if (this == Linear) onLinear();
        else if (this == Canary) onCanary();
        else otherwise(Value);
    }
}
