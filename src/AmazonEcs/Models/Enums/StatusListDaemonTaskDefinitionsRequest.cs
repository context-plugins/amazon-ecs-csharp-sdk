using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The daemon task definition status to filter the ListDaemonTaskDefinitions results with. By default, only ACTIVE daemon task definitions are listed. If you set this parameter to DELETE_IN_PROGRESS, only daemon task definitions that are in the process of being deleted are listed. If you set this parameter to ALL, all daemon task definitions are listed regardless of status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusListDaemonTaskDefinitionsRequest>))]
public sealed class StatusListDaemonTaskDefinitionsRequest : OpenStringEnum<StatusListDaemonTaskDefinitionsRequest>
{
    private StatusListDaemonTaskDefinitionsRequest(string value) : base(value)
    {
    }

    public static readonly StatusListDaemonTaskDefinitionsRequest Active = new("ACTIVE");

    public static readonly StatusListDaemonTaskDefinitionsRequest DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusListDaemonTaskDefinitionsRequest All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleteInProgress, Action onAll, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
