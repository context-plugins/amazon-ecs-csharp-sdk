using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListGatewayClusterAssociationsRequest>))]
public sealed class StatusListGatewayClusterAssociationsRequest : OpenStringEnum<StatusListGatewayClusterAssociationsRequest>
{
    private StatusListGatewayClusterAssociationsRequest(string value) : base(value)
    {
    }

    public static readonly StatusListGatewayClusterAssociationsRequest Active = new("ACTIVE");

    public static readonly StatusListGatewayClusterAssociationsRequest Disassociating = new("DISASSOCIATING");

    public static readonly StatusListGatewayClusterAssociationsRequest Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDisassociating,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDisassociating, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Disassociating) onDisassociating();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
