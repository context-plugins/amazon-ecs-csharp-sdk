using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether the gateway propagates its tags to the infrastructure it manages.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsGateway>))]
public sealed class PropagateTagsGateway : OpenStringEnum<PropagateTagsGateway>
{
    private PropagateTagsGateway(string value) : base(value)
    {
    }

    public static readonly PropagateTagsGateway None = new("NONE");

    public static readonly PropagateTagsGateway Gateway = new("GATEWAY");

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
