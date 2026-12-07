using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether to propagate the tags from the daemon to the daemon tasks. If you don't specify a value, the tags aren't propagated. You can only propagate tags to daemon tasks during task creation. To add tags to a task after task creation, use the TagResource API action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsAmazonEc2ContainerServiceDaemonApi>))]
public sealed class PropagateTagsAmazonEc2ContainerServiceDaemonApi : OpenStringEnum<PropagateTagsAmazonEc2ContainerServiceDaemonApi>
{
    private PropagateTagsAmazonEc2ContainerServiceDaemonApi(string value) : base(value)
    {
    }

    public static readonly PropagateTagsAmazonEc2ContainerServiceDaemonApi Daemon = new("DAEMON");

    public static readonly PropagateTagsAmazonEc2ContainerServiceDaemonApi None = new("NONE");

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
