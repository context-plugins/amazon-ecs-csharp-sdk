using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The time when Amazon ECS removes the source revisions' tasks relative to deployment completion. The valid values are: BLOCKING—Amazon ECS removes the previous tasks before it marks the deployment as successful. DEFERRED—Amazon ECS marks the deployment successful, and then removes the previous tasks in the background.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceServiceRevisionCleanup>))]
public sealed class SourceServiceRevisionCleanup : OpenStringEnum<SourceServiceRevisionCleanup>
{
    private SourceServiceRevisionCleanup(string value) : base(value)
    {
    }

    public static readonly SourceServiceRevisionCleanup Blocking = new("BLOCKING");

    public static readonly SourceServiceRevisionCleanup Deferred = new("DEFERRED");

    public TResult Match<TResult>(Func<TResult> onBlocking,
        Func<TResult> onDeferred,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blocking => onBlocking(),
            _ when this == Deferred => onDeferred(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlocking, Action onDeferred, Action<string> otherwise)
    {
        if (this == Blocking) onBlocking();
        else if (this == Deferred) onDeferred();
        else otherwise(Value);
    }
}
