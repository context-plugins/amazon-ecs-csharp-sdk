using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The CPU architecture that the task runs on. If you don't specify a value, the service keeps its current architecture. Valid values: X86_64 - The x86 64-bit architecture. ARM64 - The 64-bit ARM architecture. Changing the architecture starts a new deployment that replaces the running tasks. Ensure that the container image you specify supports the architecture you choose. The operating system family for an Express service is always LINUX. You can't specify cpuArchitecture together with taskDefinitionArn.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CpuArchitectureUpdateExpressGatewayServiceRequest>))]
public sealed class CpuArchitectureUpdateExpressGatewayServiceRequest : OpenStringEnum<CpuArchitectureUpdateExpressGatewayServiceRequest>
{
    private CpuArchitectureUpdateExpressGatewayServiceRequest(string value) : base(value)
    {
    }

    public static readonly CpuArchitectureUpdateExpressGatewayServiceRequest X8664 = new("X86_64");

    public static readonly CpuArchitectureUpdateExpressGatewayServiceRequest Arm64 = new("ARM64");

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
