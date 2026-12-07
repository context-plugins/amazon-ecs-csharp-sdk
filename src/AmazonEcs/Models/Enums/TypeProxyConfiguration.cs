using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The proxy type. The only supported value is APPMESH.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeProxyConfiguration>))]
public sealed class TypeProxyConfiguration : OpenStringEnum<TypeProxyConfiguration>
{
    private TypeProxyConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeProxyConfiguration Appmesh = new("APPMESH");

    public TResult Match<TResult>(Func<TResult> onAppmesh, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Appmesh => onAppmesh(),
            _ => otherwise(Value)
        };

    public void Match(Action onAppmesh, Action<string> otherwise)
    {
        if (this == Appmesh) onAppmesh();
        else otherwise(Value);
    }
}
