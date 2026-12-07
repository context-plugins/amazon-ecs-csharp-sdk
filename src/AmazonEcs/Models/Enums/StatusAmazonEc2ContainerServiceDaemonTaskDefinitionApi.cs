using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the daemon task definition. The valid values are ACTIVE, DELETE_IN_PROGRESS, and DELETED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonEc2ContainerServiceDaemonTaskDefinitionApi>))]
public sealed class StatusAmazonEc2ContainerServiceDaemonTaskDefinitionApi : OpenStringEnum<StatusAmazonEc2ContainerServiceDaemonTaskDefinitionApi>
{
    private StatusAmazonEc2ContainerServiceDaemonTaskDefinitionApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonEc2ContainerServiceDaemonTaskDefinitionApi Active = new("ACTIVE");

    public static readonly StatusAmazonEc2ContainerServiceDaemonTaskDefinitionApi DeleteInProgress = new(
        "DELETE_IN_PROGRESS");

    public static readonly StatusAmazonEc2ContainerServiceDaemonTaskDefinitionApi Deleted = new("DELETED");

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
