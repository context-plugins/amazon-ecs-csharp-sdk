using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// How the GPU is shared between containers. Valid values: IDLE - No containers are assigned to the GPU, and all of its memory is available. NVIDIA_MPS - One or more containers share the GPU by using NVIDIA Multi-Process Service (MPS). DEDICATED - One container has exclusive use of the GPU.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SharingMode>))]
public sealed class SharingMode : OpenStringEnum<SharingMode>
{
    private SharingMode(string value) : base(value)
    {
    }

    public static readonly SharingMode Idle = new("IDLE");

    public static readonly SharingMode NvidiaMps = new("NVIDIA_MPS");

    public static readonly SharingMode Dedicated = new("DEDICATED");

    public TResult Match<TResult>(Func<TResult> onIdle,
        Func<TResult> onNvidiaMps,
        Func<TResult> onDedicated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Idle => onIdle(),
            _ when this == NvidiaMps => onNvidiaMps(),
            _ when this == Dedicated => onDedicated(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdle, Action onNvidiaMps, Action onDedicated, Action<string> otherwise)
    {
        if (this == Idle) onIdle();
        else if (this == NvidiaMps) onNvidiaMps();
        else if (this == Dedicated) onDedicated();
        else otherwise(Value);
    }
}
