using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The application protocol that's used for the port mapping. This parameter only applies to Service Connect. We recommend that you set this parameter to be consistent with the protocol that your application uses. If you set this parameter, Amazon ECS adds protocol-specific connection handling to the Service Connect proxy. If you set this parameter, Amazon ECS adds protocol-specific telemetry in the Amazon ECS console and CloudWatch. If you don't set a value for this parameter, then TCP is used. However, Amazon ECS doesn't add protocol-specific telemetry for TCP. appProtocol is immutable in a Ser
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AppProtocol>))]
public sealed class AppProtocol : OpenStringEnum<AppProtocol>
{
    private AppProtocol(string value) : base(value)
    {
    }

    public static readonly AppProtocol Http = new("http");

    public static readonly AppProtocol Http2 = new("http2");

    public static readonly AppProtocol Grpc = new("grpc");

    public TResult Match<TResult>(Func<TResult> onHttp,
        Func<TResult> onHttp2,
        Func<TResult> onGrpc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == Http2 => onHttp2(),
            _ when this == Grpc => onGrpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onHttp2, Action onGrpc, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == Http2) onHttp2();
        else if (this == Grpc) onGrpc();
        else otherwise(Value);
    }
}
