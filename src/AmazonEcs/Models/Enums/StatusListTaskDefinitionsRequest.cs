using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The task definition status to filter the ListTaskDefinitions results with. By default, only ACTIVE task definitions are listed. By setting this parameter to INACTIVE, you can view task definitions that are INACTIVE as long as an active task or service still references them. If you paginate the resulting output, be sure to keep the status value constant in each subsequent request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusListTaskDefinitionsRequest>))]
public sealed class StatusListTaskDefinitionsRequest : OpenStringEnum<StatusListTaskDefinitionsRequest>
{
    private StatusListTaskDefinitionsRequest(string value) : base(value)
    {
    }

    public static readonly StatusListTaskDefinitionsRequest Active = new("ACTIVE");

    public static readonly StatusListTaskDefinitionsRequest Inactive = new("INACTIVE");

    public static readonly StatusListTaskDefinitionsRequest DeleteInProgress = new("DELETE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onDeleteInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onDeleteInProgress, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else otherwise(Value);
    }
}
