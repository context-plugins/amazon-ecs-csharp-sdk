using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the gateway. After a successful delete, the status is DELETED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteGatewayResponse>))]
public sealed class StatusDeleteGatewayResponse : OpenStringEnum<StatusDeleteGatewayResponse>
{
    private StatusDeleteGatewayResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteGatewayResponse Active = new("ACTIVE");

    public static readonly StatusDeleteGatewayResponse UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StatusDeleteGatewayResponse UpdateComplete = new("UPDATE_COMPLETE");

    public static readonly StatusDeleteGatewayResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusDeleteGatewayResponse Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateComplete,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onUpdateInProgress,
        Action onUpdateComplete,
        Action onUpdateFailed,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
