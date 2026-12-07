using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether the load balancers the gateway manages are internet-facing or internal. The default is internet-facing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scheme>))]
public sealed class Scheme : OpenStringEnum<Scheme>
{
    private Scheme(string value) : base(value)
    {
    }

    public static readonly Scheme InternetFacing = new("internet-facing");

    public static readonly Scheme Internal = new("internal");

    public TResult Match<TResult>(Func<TResult> onInternetFacing,
        Func<TResult> onInternal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternetFacing => onInternetFacing(),
            _ when this == Internal => onInternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternetFacing, Action onInternal, Action<string> otherwise)
    {
        if (this == InternetFacing) onInternetFacing();
        else if (this == Internal) onInternal();
        else otherwise(Value);
    }
}
