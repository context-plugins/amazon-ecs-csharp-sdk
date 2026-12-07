using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Indicates whether to include instance types with local storage. Set to included to allow local storage, excluded to exclude it, or required to use only instances with local storage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocalStorage>))]
public sealed class LocalStorage : OpenStringEnum<LocalStorage>
{
    private LocalStorage(string value) : base(value)
    {
    }

    public static readonly LocalStorage Included = new("included");

    public static readonly LocalStorage Required = new("required");

    public static readonly LocalStorage Excluded = new("excluded");

    public TResult Match<TResult>(Func<TResult> onIncluded,
        Func<TResult> onRequired,
        Func<TResult> onExcluded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Included => onIncluded(),
            _ when this == Required => onRequired(),
            _ when this == Excluded => onExcluded(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncluded, Action onRequired, Action onExcluded, Action<string> otherwise)
    {
        if (this == Included) onIncluded();
        else if (this == Required) onRequired();
        else if (this == Excluded) onExcluded();
        else otherwise(Value);
    }
}
