using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the gateway. After a successful update request, the status is UPDATE_IN_PROGRESS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateGatewayResponse>))]
public sealed class StatusUpdateGatewayResponse : OpenStringEnum<StatusUpdateGatewayResponse>
{
    private StatusUpdateGatewayResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdateGatewayResponse Active = new("ACTIVE");

    public static readonly StatusUpdateGatewayResponse UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StatusUpdateGatewayResponse UpdateComplete = new("UPDATE_COMPLETE");

    public static readonly StatusUpdateGatewayResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusUpdateGatewayResponse Deleted = new("DELETED");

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
