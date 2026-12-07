using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the daemon.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonEc2ContainerServiceDaemonApi>))]
public sealed class StatusAmazonEc2ContainerServiceDaemonApi : OpenStringEnum<StatusAmazonEc2ContainerServiceDaemonApi>
{
    private StatusAmazonEc2ContainerServiceDaemonApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonEc2ContainerServiceDaemonApi Active = new("ACTIVE");

    public static readonly StatusAmazonEc2ContainerServiceDaemonApi DeleteInProgress = new("DELETE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDeleteInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleteInProgress, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else otherwise(Value);
    }
}
