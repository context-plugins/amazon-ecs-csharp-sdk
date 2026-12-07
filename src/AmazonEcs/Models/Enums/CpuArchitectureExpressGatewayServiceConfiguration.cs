using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The CPU architecture that the task runs on. Valid values: X86_64 - The x86 64-bit architecture. ARM64 - The 64-bit ARM architecture. Different service revisions can report different architectures. This value isn't returned when the service uses a customer-provided task definition that doesn't specify a CPU architecture.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CpuArchitectureExpressGatewayServiceConfiguration>))]
public sealed class CpuArchitectureExpressGatewayServiceConfiguration : OpenStringEnum<CpuArchitectureExpressGatewayServiceConfiguration>
{
    private CpuArchitectureExpressGatewayServiceConfiguration(string value) : base(value)
    {
    }

    public static readonly CpuArchitectureExpressGatewayServiceConfiguration X8664 = new("X86_64");

    public static readonly CpuArchitectureExpressGatewayServiceConfiguration Arm64 = new("ARM64");

    public TResult Match<TResult>(Func<TResult> onX8664, Func<TResult> onArm64, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == X8664 => onX8664(),
            _ when this == Arm64 => onArm64(),
            _ => otherwise(Value)
        };

    public void Match(Action onX8664, Action onArm64, Action<string> otherwise)
    {
        if (this == X8664) onX8664();
        else if (this == Arm64) onArm64();
        else otherwise(Value);
    }
}
