using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The task desired status to use when filtering the ListTasks results. Specifying a desiredStatus of STOPPED limits the results to tasks that Amazon ECS has set the desired status to STOPPED. This can be useful for debugging tasks that aren't starting properly or have died or finished. The default status filter is RUNNING, which shows tasks that Amazon ECS has set the desired status to RUNNING. Although you can filter results based on a desired status of PENDING, this doesn't return any results. Amazon ECS never sets the desired status of a task to that value (only a task's lastStatus may have a
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesiredStatus>))]
public sealed class DesiredStatus : OpenStringEnum<DesiredStatus>
{
    private DesiredStatus(string value) : base(value)
    {
    }

    public static readonly DesiredStatus Running = new("RUNNING");

    public static readonly DesiredStatus Pending = new("PENDING");

    public static readonly DesiredStatus Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onPending,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Pending => onPending(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onPending, Action onStopped, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Pending) onPending();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
