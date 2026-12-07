using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The container instance health status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonEc2ContainerServiceContainerInstancesApi>))]
public sealed class StatusAmazonEc2ContainerServiceContainerInstancesApi : OpenStringEnum<StatusAmazonEc2ContainerServiceContainerInstancesApi>
{
    private StatusAmazonEc2ContainerServiceContainerInstancesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonEc2ContainerServiceContainerInstancesApi Ok = new("OK");

    public static readonly StatusAmazonEc2ContainerServiceContainerInstancesApi Impaired = new("IMPAIRED");

    public static readonly StatusAmazonEc2ContainerServiceContainerInstancesApi InsufficientData = new(
        "INSUFFICIENT_DATA");

    public static readonly StatusAmazonEc2ContainerServiceContainerInstancesApi Initializing = new("INITIALIZING");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onImpaired,
        Func<TResult> onInsufficientData,
        Func<TResult> onInitializing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Impaired => onImpaired(),
            _ when this == InsufficientData => onInsufficientData(),
            _ when this == Initializing => onInitializing(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk,
        Action onImpaired,
        Action onInsufficientData,
        Action onInitializing,
        Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Impaired) onImpaired();
        else if (this == InsufficientData) onInsufficientData();
        else if (this == Initializing) onInitializing();
        else otherwise(Value);
    }
}
