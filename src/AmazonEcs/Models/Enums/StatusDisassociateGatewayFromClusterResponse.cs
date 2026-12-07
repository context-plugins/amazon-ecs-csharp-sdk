using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the association. After a successful request, the status is DISASSOCIATING until all routes are removed, after which the association is deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDisassociateGatewayFromClusterResponse>))]
public sealed class StatusDisassociateGatewayFromClusterResponse : OpenStringEnum<StatusDisassociateGatewayFromClusterResponse>
{
    private StatusDisassociateGatewayFromClusterResponse(string value) : base(value)
    {
    }

    public static readonly StatusDisassociateGatewayFromClusterResponse Active = new("ACTIVE");

    public static readonly StatusDisassociateGatewayFromClusterResponse Disassociating = new("DISASSOCIATING");

    public static readonly StatusDisassociateGatewayFromClusterResponse Inactive = new("INACTIVE");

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
