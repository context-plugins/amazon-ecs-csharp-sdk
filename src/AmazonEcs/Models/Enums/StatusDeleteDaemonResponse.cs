using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the daemon. After you call DeleteDaemon, the status changes to DELETE_IN_PROGRESS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteDaemonResponse>))]
public sealed class StatusDeleteDaemonResponse : OpenStringEnum<StatusDeleteDaemonResponse>
{
    private StatusDeleteDaemonResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteDaemonResponse Active = new("ACTIVE");

    public static readonly StatusDeleteDaemonResponse DeleteInProgress = new("DELETE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDeleteInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleteInProgress, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else otherwise(Value);
    }
}
