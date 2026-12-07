using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether the load balancers the gateway manages are internet-facing or internal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SchemeDescribeGatewayAlbConfiguration>))]
public sealed class SchemeDescribeGatewayAlbConfiguration : OpenStringEnum<SchemeDescribeGatewayAlbConfiguration>
{
    private SchemeDescribeGatewayAlbConfiguration(string value) : base(value)
    {
    }

    public static readonly SchemeDescribeGatewayAlbConfiguration InternetFacing = new("internet-facing");

    public static readonly SchemeDescribeGatewayAlbConfiguration Internal = new("internal");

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
