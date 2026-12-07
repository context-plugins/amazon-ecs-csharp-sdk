using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The access type of the gateway ingress path. Valid values: PUBLIC - The ingress path is publicly accessible. PRIVATE - The ingress path is only accessible privately.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessTypeGatewayConnection>))]
public sealed class AccessTypeGatewayConnection : OpenStringEnum<AccessTypeGatewayConnection>
{
    private AccessTypeGatewayConnection(string value) : base(value)
    {
    }

    public static readonly AccessTypeGatewayConnection Public = new("PUBLIC");

    public static readonly AccessTypeGatewayConnection Private = new("PRIVATE");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onPrivate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Private => onPrivate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onPrivate, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Private) onPrivate();
        else otherwise(Value);
    }
}
