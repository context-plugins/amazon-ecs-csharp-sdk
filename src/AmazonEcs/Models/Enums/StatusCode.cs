using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the Express service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCode>))]
public sealed class StatusCode : OpenStringEnum<StatusCode>
{
    private StatusCode(string value) : base(value)
    {
    }

    public static readonly StatusCode Active = new("ACTIVE");

    public static readonly StatusCode Draining = new("DRAINING");

    public static readonly StatusCode Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDraining,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Draining => onDraining(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDraining, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Draining) onDraining();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
