using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListDaemonDeploymentsRequest>))]
public sealed class StatusListDaemonDeploymentsRequest : OpenStringEnum<StatusListDaemonDeploymentsRequest>
{
    private StatusListDaemonDeploymentsRequest(string value) : base(value)
    {
    }

    public static readonly StatusListDaemonDeploymentsRequest Pending = new("PENDING");

    public static readonly StatusListDaemonDeploymentsRequest Successful = new("SUCCESSFUL");

    public static readonly StatusListDaemonDeploymentsRequest Stopped = new("STOPPED");

    public static readonly StatusListDaemonDeploymentsRequest StopRequested = new("STOP_REQUESTED");

    public static readonly StatusListDaemonDeploymentsRequest InProgress = new("IN_PROGRESS");

    public static readonly StatusListDaemonDeploymentsRequest RollbackInProgress = new("ROLLBACK_IN_PROGRESS");

    public static readonly StatusListDaemonDeploymentsRequest RollbackSuccessful = new("ROLLBACK_SUCCESSFUL");

    public static readonly StatusListDaemonDeploymentsRequest RollbackFailed = new("ROLLBACK_FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onSuccessful,
        Func<TResult> onStopped,
        Func<TResult> onStopRequested,
        Func<TResult> onInProgress,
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
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == RollbackSuccessful) onRollbackSuccessful();
        else if (this == RollbackFailed) onRollbackFailed();
        else otherwise(Value);
    }
}
