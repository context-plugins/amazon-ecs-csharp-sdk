using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of access to the endpoint for the Express service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessTypeAmazonEc2ContainerServiceExpressGatewayServiceApi>))]
public sealed class AccessTypeAmazonEc2ContainerServiceExpressGatewayServiceApi : OpenStringEnum<AccessTypeAmazonEc2ContainerServiceExpressGatewayServiceApi>
{
    private AccessTypeAmazonEc2ContainerServiceExpressGatewayServiceApi(string value) : base(value)
    {
    }

    public static readonly AccessTypeAmazonEc2ContainerServiceExpressGatewayServiceApi Public = new("PUBLIC");

    public static readonly AccessTypeAmazonEc2ContainerServiceExpressGatewayServiceApi Private = new("PRIVATE");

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
