using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether the gateway is publicly accessible (PUBLIC) or private (PRIVATE). The gateway derives this value from its scheme when you create the gateway, and the value is immutable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessTypeAmazonEc2ContainerServiceGatewayApi>))]
public sealed class AccessTypeAmazonEc2ContainerServiceGatewayApi : OpenStringEnum<AccessTypeAmazonEc2ContainerServiceGatewayApi>
{
    private AccessTypeAmazonEc2ContainerServiceGatewayApi(string value) : base(value)
    {
    }

    public static readonly AccessTypeAmazonEc2ContainerServiceGatewayApi Public = new("PUBLIC");

    public static readonly AccessTypeAmazonEc2ContainerServiceGatewayApi Private = new("PRIVATE");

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
