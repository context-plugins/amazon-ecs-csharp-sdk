using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The action Amazon ECS takes when the lifecycle hook times out. Valid values are: CONTINUE - Proceeds the deployment to the next lifecycle stage. ROLLBACK - Rolls back the deployment to the previous service revision. Default: ROLLBACK
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Rollback = new("ROLLBACK");

    public static readonly ActionEnum Continue = new("CONTINUE");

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
