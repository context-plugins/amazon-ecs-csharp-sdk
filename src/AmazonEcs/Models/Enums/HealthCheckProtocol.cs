using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The protocol that the gateway uses to perform health checks. Valid values: HTTP - Health checks are performed over HTTP. HTTPS - Health checks are performed over HTTPS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthCheckProtocol>))]
public sealed class HealthCheckProtocol : OpenStringEnum<HealthCheckProtocol>
{
    private HealthCheckProtocol(string value) : base(value)
    {
    }

    public static readonly HealthCheckProtocol Http = new("HTTP");

    public static readonly HealthCheckProtocol Https = new("HTTPS");

    public TResult Match<TResult>(Func<TResult> onHttp, Func<TResult> onHttps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == Https => onHttps(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onHttps, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == Https) onHttps();
        else otherwise(Value);
    }
}
