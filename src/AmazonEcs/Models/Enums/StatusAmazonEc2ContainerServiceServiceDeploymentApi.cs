using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the lifecycle hook. Valid values include AWAITING_ACTION, IN_PROGRESS, SUCCEEDED, FAILED, and TIMED_OUT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonEc2ContainerServiceServiceDeploymentApi>))]
public sealed class StatusAmazonEc2ContainerServiceServiceDeploymentApi : OpenStringEnum<StatusAmazonEc2ContainerServiceServiceDeploymentApi>
{
    private StatusAmazonEc2ContainerServiceServiceDeploymentApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonEc2ContainerServiceServiceDeploymentApi AwaitingAction = new("AWAITING_ACTION");

    public static readonly StatusAmazonEc2ContainerServiceServiceDeploymentApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonEc2ContainerServiceServiceDeploymentApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAmazonEc2ContainerServiceServiceDeploymentApi Failed = new("FAILED");

    public static readonly StatusAmazonEc2ContainerServiceServiceDeploymentApi TimedOut = new("TIMED_OUT");

    public TResult Match<TResult>(Func<TResult> onAwaitingAction,
        Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onTimedOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwaitingAction => onAwaitingAction(),
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == TimedOut => onTimedOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwaitingAction,
        Action onInProgress,
        Action onSucceeded,
        Action onFailed,
        Action onTimedOut,
        Action<string> otherwise)
    {
        if (this == AwaitingAction) onAwaitingAction();
        else if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == TimedOut) onTimedOut();
        else otherwise(Value);
    }
}
