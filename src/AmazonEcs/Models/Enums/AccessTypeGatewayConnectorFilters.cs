using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AccessTypeGatewayConnectorFilters>))]
public sealed class AccessTypeGatewayConnectorFilters : OpenStringEnum<AccessTypeGatewayConnectorFilters>
{
    private AccessTypeGatewayConnectorFilters(string value) : base(value)
    {
    }

    public static readonly AccessTypeGatewayConnectorFilters Public = new("PUBLIC");

    public static readonly AccessTypeGatewayConnectorFilters Private = new("PRIVATE");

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
