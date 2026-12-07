using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The managed termination protection setting to use for the Auto Scaling group capacity provider. This determines whether the Auto Scaling group has managed termination protection. When using managed termination protection, managed scaling must also be used otherwise managed termination protection doesn't work. When managed termination protection is on, Amazon ECS prevents the Amazon EC2 instances in an Auto Scaling group that contain tasks from being terminated during a scale-in action. The Auto Scaling group and each instance in the Auto Scaling group must have instance protection from scale-i
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedTerminationProtectionAutoScalingGroupProviderUpdate>))]
public sealed class ManagedTerminationProtectionAutoScalingGroupProviderUpdate : OpenStringEnum<ManagedTerminationProtectionAutoScalingGroupProviderUpdate>
{
    private ManagedTerminationProtectionAutoScalingGroupProviderUpdate(string value) : base(value)
    {
    }

    public static readonly ManagedTerminationProtectionAutoScalingGroupProviderUpdate Enabled = new("ENABLED");

    public static readonly ManagedTerminationProtectionAutoScalingGroupProviderUpdate Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
