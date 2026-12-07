using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The unit of measure for the scale value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit Percent = new("PERCENT");

    public TResult Match<TResult>(Func<TResult> onPercent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Percent => onPercent(),
            _ => otherwise(Value)
        };

    public void Match(Action onPercent, Action<string> otherwise)
    {
        if (this == Percent) onPercent();
        else otherwise(Value);
    }
}
