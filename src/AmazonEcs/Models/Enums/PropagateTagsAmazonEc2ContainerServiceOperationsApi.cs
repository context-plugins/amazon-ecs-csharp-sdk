using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether tags are propagated from the daemon to the daemon tasks.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsAmazonEc2ContainerServiceOperationsApi>))]
public sealed class PropagateTagsAmazonEc2ContainerServiceOperationsApi : OpenStringEnum<PropagateTagsAmazonEc2ContainerServiceOperationsApi>
{
    private PropagateTagsAmazonEc2ContainerServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly PropagateTagsAmazonEc2ContainerServiceOperationsApi Daemon = new("DAEMON");

    public static readonly PropagateTagsAmazonEc2ContainerServiceOperationsApi None = new("NONE");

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
