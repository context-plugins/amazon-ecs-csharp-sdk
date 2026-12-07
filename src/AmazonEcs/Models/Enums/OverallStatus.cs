using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The overall health status of the container instance. This is an aggregate status of all container instance health checks.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OverallStatus>))]
public sealed class OverallStatus : OpenStringEnum<OverallStatus>
{
    private OverallStatus(string value) : base(value)
    {
    }

    public static readonly OverallStatus Ok = new("OK");

    public static readonly OverallStatus Impaired = new("IMPAIRED");

    public static readonly OverallStatus InsufficientData = new("INSUFFICIENT_DATA");

    public static readonly OverallStatus Initializing = new("INITIALIZING");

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
