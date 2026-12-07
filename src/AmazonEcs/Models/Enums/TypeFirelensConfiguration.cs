using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The log router to use. The valid values are fluentd or fluentbit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFirelensConfiguration>))]
public sealed class TypeFirelensConfiguration : OpenStringEnum<TypeFirelensConfiguration>
{
    private TypeFirelensConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeFirelensConfiguration Fluentd = new("fluentd");

    public static readonly TypeFirelensConfiguration Fluentbit = new("fluentbit");

    public TResult Match<TResult>(Func<TResult> onFluentd,
        Func<TResult> onFluentbit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fluentd => onFluentd(),
            _ when this == Fluentbit => onFluentbit(),
            _ => otherwise(Value)
        };

    public void Match(Action onFluentd, Action onFluentbit, Action<string> otherwise)
    {
        if (this == Fluentd) onFluentd();
        else if (this == Fluentbit) onFluentbit();
        else otherwise(Value);
    }
}
