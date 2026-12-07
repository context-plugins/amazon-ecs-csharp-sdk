using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the daemon task definition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDaemonTaskDefinitionSummary>))]
public sealed class StatusDaemonTaskDefinitionSummary : OpenStringEnum<StatusDaemonTaskDefinitionSummary>
{
    private StatusDaemonTaskDefinitionSummary(string value) : base(value)
    {
    }

    public static readonly StatusDaemonTaskDefinitionSummary Active = new("ACTIVE");

    public static readonly StatusDaemonTaskDefinitionSummary DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusDaemonTaskDefinitionSummary Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleteInProgress, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
