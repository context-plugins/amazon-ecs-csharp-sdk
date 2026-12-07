using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The rolloutState of a service is only returned for services that use the rolling update (ECS) deployment type that aren't behind a Classic Load Balancer. The rollout state of the deployment. When a service deployment is started, it begins in an IN_PROGRESS state. When the service reaches a steady state, the deployment transitions to a COMPLETED state. If the service fails to reach a steady state and circuit breaker is turned on, the deployment transitions to a FAILED state. A deployment in FAILED state doesn't launch any new tasks. For more information, see DeploymentCircuitBreaker.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RolloutState>))]
public sealed class RolloutState : OpenStringEnum<RolloutState>
{
    private RolloutState(string value) : base(value)
    {
    }

    public static readonly RolloutState Completed = new("COMPLETED");

    public static readonly RolloutState Failed = new("FAILED");

    public static readonly RolloutState InProgress = new("IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onFailed, Action onInProgress, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else otherwise(Value);
    }
}
