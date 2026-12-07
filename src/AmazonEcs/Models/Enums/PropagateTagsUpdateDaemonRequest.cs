using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether to propagate the tags from the daemon to the daemon tasks. If you don't specify a value, the tags aren't propagated. You can only propagate tags to daemon tasks during task creation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsUpdateDaemonRequest>))]
public sealed class PropagateTagsUpdateDaemonRequest : OpenStringEnum<PropagateTagsUpdateDaemonRequest>
{
    private PropagateTagsUpdateDaemonRequest(string value) : base(value)
    {
    }

    public static readonly PropagateTagsUpdateDaemonRequest Daemon = new("DAEMON");

    public static readonly PropagateTagsUpdateDaemonRequest None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onDaemon, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daemon => onDaemon(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaemon, Action onNone, Action<string> otherwise)
    {
        if (this == Daemon) onDaemon();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
