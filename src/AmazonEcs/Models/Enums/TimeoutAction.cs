using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The action Amazon ECS takes when the lifecycle hook times out. Valid values are CONTINUE and ROLLBACK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimeoutAction>))]
public sealed class TimeoutAction : OpenStringEnum<TimeoutAction>
{
    private TimeoutAction(string value) : base(value)
    {
    }

    public static readonly TimeoutAction Rollback = new("ROLLBACK");

    public static readonly TimeoutAction Continue = new("CONTINUE");

    public TResult Match<TResult>(Func<TResult> onRollback,
        Func<TResult> onContinue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rollback => onRollback(),
            _ when this == Continue => onContinue(),
            _ => otherwise(Value)
        };

    public void Match(Action onRollback, Action onContinue, Action<string> otherwise)
    {
        if (this == Rollback) onRollback();
        else if (this == Continue) onContinue();
        else otherwise(Value);
    }
}
