using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the task definition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonEc2ContainerServiceTaskDefinitionsApi>))]
public sealed class StatusAmazonEc2ContainerServiceTaskDefinitionsApi : OpenStringEnum<StatusAmazonEc2ContainerServiceTaskDefinitionsApi>
{
    private StatusAmazonEc2ContainerServiceTaskDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonEc2ContainerServiceTaskDefinitionsApi Active = new("ACTIVE");

    public static readonly StatusAmazonEc2ContainerServiceTaskDefinitionsApi Inactive = new("INACTIVE");

    public static readonly StatusAmazonEc2ContainerServiceTaskDefinitionsApi DeleteInProgress = new(
        "DELETE_IN_PROGRESS");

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
