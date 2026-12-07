using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// How you want Amazon ECS to stop the service. The valid values are ROLLBACK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StopType>))]
public sealed class StopType : OpenStringEnum<StopType>
{
    private StopType(string value) : base(value)
    {
    }

    public static readonly StopType Abort = new("ABORT");

    public static readonly StopType Rollback = new("ROLLBACK");

    public TResult Match<TResult>(Func<TResult> onAbort, Func<TResult> onRollback, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Abort => onAbort(),
            _ when this == Rollback => onRollback(),
            _ => otherwise(Value)
        };

    public void Match(Action onAbort, Action onRollback, Action<string> otherwise)
    {
        if (this == Abort) onAbort();
        else if (this == Rollback) onRollback();
        else otherwise(Value);
    }
}
