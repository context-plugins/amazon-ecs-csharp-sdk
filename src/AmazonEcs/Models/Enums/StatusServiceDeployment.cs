using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The service deployment state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusServiceDeployment>))]
public sealed class StatusServiceDeployment : OpenStringEnum<StatusServiceDeployment>
{
    private StatusServiceDeployment(string value) : base(value)
    {
    }

    public static readonly StatusServiceDeployment Pending = new("PENDING");

    public static readonly StatusServiceDeployment Successful = new("SUCCESSFUL");

    public static readonly StatusServiceDeployment Stopped = new("STOPPED");

    public static readonly StatusServiceDeployment StopRequested = new("STOP_REQUESTED");

    public static readonly StatusServiceDeployment InProgress = new("IN_PROGRESS");

    public static readonly StatusServiceDeployment RollbackRequested = new("ROLLBACK_REQUESTED");

    public static readonly StatusServiceDeployment RollbackInProgress = new("ROLLBACK_IN_PROGRESS");

    public static readonly StatusServiceDeployment RollbackSuccessful = new("ROLLBACK_SUCCESSFUL");

    public static readonly StatusServiceDeployment RollbackFailed = new("ROLLBACK_FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onSuccessful,
        Func<TResult> onStopped,
        Func<TResult> onStopRequested,
        Func<TResult> onInProgress,
        Func<TResult> onRollbackRequested,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onRollbackSuccessful,
        Func<TResult> onRollbackFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Successful => onSuccessful(),
            _ when this == Stopped => onStopped(),
            _ when this == StopRequested => onStopRequested(),
            _ when this == InProgress => onInProgress(),
            _ when this == RollbackRequested => onRollbackRequested(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == RollbackSuccessful => onRollbackSuccessful(),
            _ when this == RollbackFailed => onRollbackFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onSuccessful,
        Action onStopped,
        Action onStopRequested,
        Action onInProgress,
        Action onRollbackRequested,
        Action onRollbackInProgress,
        Action onRollbackSuccessful,
        Action onRollbackFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Successful) onSuccessful();
        else if (this == Stopped) onStopped();
        else if (this == StopRequested) onStopRequested();
        else if (this == InProgress) onInProgress();
        else if (this == RollbackRequested) onRollbackRequested();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == RollbackSuccessful) onRollbackSuccessful();
        else if (this == RollbackFailed) onRollbackFailed();
        else otherwise(Value);
    }
}
