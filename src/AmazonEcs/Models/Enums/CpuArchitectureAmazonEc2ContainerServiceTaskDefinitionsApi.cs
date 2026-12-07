using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The CPU architecture. You can run your Linux tasks on an ARM-based platform by setting the value to ARM64. This option is available for tasks that run on Linux Amazon EC2 instance, Amazon ECS Managed Instances, or Linux containers on Fargate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CpuArchitectureAmazonEc2ContainerServiceTaskDefinitionsApi>))]
public sealed class CpuArchitectureAmazonEc2ContainerServiceTaskDefinitionsApi : OpenStringEnum<CpuArchitectureAmazonEc2ContainerServiceTaskDefinitionsApi>
{
    private CpuArchitectureAmazonEc2ContainerServiceTaskDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly CpuArchitectureAmazonEc2ContainerServiceTaskDefinitionsApi X8664 = new("X86_64");

    public static readonly CpuArchitectureAmazonEc2ContainerServiceTaskDefinitionsApi Arm64 = new("ARM64");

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
