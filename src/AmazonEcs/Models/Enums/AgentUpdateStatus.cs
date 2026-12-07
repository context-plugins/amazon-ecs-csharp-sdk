using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the most recent agent update. If an update wasn't ever requested, this value is NULL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentUpdateStatus>))]
public sealed class AgentUpdateStatus : OpenStringEnum<AgentUpdateStatus>
{
    private AgentUpdateStatus(string value) : base(value)
    {
    }

    public static readonly AgentUpdateStatus Pending = new("PENDING");

    public static readonly AgentUpdateStatus Staging = new("STAGING");

    public static readonly AgentUpdateStatus Staged = new("STAGED");

    public static readonly AgentUpdateStatus Updating = new("UPDATING");

    public static readonly AgentUpdateStatus Updated = new("UPDATED");

    public static readonly AgentUpdateStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onStaging,
        Func<TResult> onStaged,
        Func<TResult> onUpdating,
        Func<TResult> onUpdated,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Staging => onStaging(),
            _ when this == Staged => onStaged(),
            _ when this == Updating => onUpdating(),
            _ when this == Updated => onUpdated(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onStaging,
        Action onStaged,
        Action onUpdating,
        Action onUpdated,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Staging) onStaging();
        else if (this == Staged) onStaged();
        else if (this == Updating) onUpdating();
        else if (this == Updated) onUpdated();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
