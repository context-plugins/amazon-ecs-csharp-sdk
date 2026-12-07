using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The task definition family status to filter the ListTaskDefinitionFamilies results with. By default, both ACTIVE and INACTIVE task definition families are listed. If this parameter is set to ACTIVE, only task definition families that have an ACTIVE task definition revision are returned. If this parameter is set to INACTIVE, only task definition families that do not have any ACTIVE task definition revisions are returned. If you paginate the resulting output, be sure to keep the status value constant in each subsequent request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusListTaskDefinitionFamiliesRequest>))]
public sealed class StatusListTaskDefinitionFamiliesRequest : OpenStringEnum<StatusListTaskDefinitionFamiliesRequest>
{
    private StatusListTaskDefinitionFamiliesRequest(string value) : base(value)
    {
    }

    public static readonly StatusListTaskDefinitionFamiliesRequest Active = new("ACTIVE");

    public static readonly StatusListTaskDefinitionFamiliesRequest Inactive = new("INACTIVE");

    public static readonly StatusListTaskDefinitionFamiliesRequest All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onAll, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
