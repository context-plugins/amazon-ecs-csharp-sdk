using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether to propagate the tags from the gateway to the infrastructure that the gateway manages. The default is GATEWAY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsAmazonEc2ContainerServiceGatewayApi>))]
public sealed class PropagateTagsAmazonEc2ContainerServiceGatewayApi : OpenStringEnum<PropagateTagsAmazonEc2ContainerServiceGatewayApi>
{
    private PropagateTagsAmazonEc2ContainerServiceGatewayApi(string value) : base(value)
    {
    }

    public static readonly PropagateTagsAmazonEc2ContainerServiceGatewayApi None = new("NONE");

    public static readonly PropagateTagsAmazonEc2ContainerServiceGatewayApi Gateway = new("GATEWAY");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onGateway, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Gateway => onGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onGateway, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Gateway) onGateway();
        else otherwise(Value);
    }
}
