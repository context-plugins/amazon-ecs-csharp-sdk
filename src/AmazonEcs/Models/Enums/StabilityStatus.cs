using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The stability status. This indicates whether the task set has reached a steady state. If the following conditions are met, the task set are in STEADY_STATE: The task runningCount is equal to the computedDesiredCount. The pendingCount is 0. There are no tasks that are running on container instances in the DRAINING status. All tasks are reporting a healthy status from the load balancers, service discovery, and container health checks. If any of those conditions aren't met, the stability status returns STABILIZING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StabilityStatus>))]
public sealed class StabilityStatus : OpenStringEnum<StabilityStatus>
{
    private StabilityStatus(string value) : base(value)
    {
    }

    public static readonly StabilityStatus SteadyState = new("STEADY_STATE");

    public static readonly StabilityStatus Stabilizing = new("STABILIZING");

    public TResult Match<TResult>(Func<TResult> onSteadyState,
        Func<TResult> onStabilizing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SteadyState => onSteadyState(),
            _ when this == Stabilizing => onStabilizing(),
            _ => otherwise(Value)
        };

    public void Match(Action onSteadyState, Action onStabilizing, Action<string> otherwise)
    {
        if (this == SteadyState) onSteadyState();
        else if (this == Stabilizing) onStabilizing();
        else otherwise(Value);
    }
}
