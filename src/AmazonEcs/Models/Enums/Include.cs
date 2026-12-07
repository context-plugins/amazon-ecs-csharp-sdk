using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Include>))]
public sealed class Include : OpenStringEnum<Include>
{
    private Include(string value) : base(value)
    {
    }

    public static readonly Include Tags = new("TAGS");

    public TResult Match<TResult>(Func<TResult> onTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tags => onTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onTags, Action<string> otherwise)
    {
        if (this == Tags) onTags();
        else otherwise(Value);
    }
}
