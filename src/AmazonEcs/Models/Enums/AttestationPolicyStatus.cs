using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The status of the attestation policy for the task. This value is present only for tasks that use the CONFIDENTIAL_SANDBOX isolation mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttestationPolicyStatus>))]
public sealed class AttestationPolicyStatus : OpenStringEnum<AttestationPolicyStatus>
{
    private AttestationPolicyStatus(string value) : base(value)
    {
    }

    public static readonly AttestationPolicyStatus Configured = new("CONFIGURED");

    public TResult Match<TResult>(Func<TResult> onConfigured, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Configured => onConfigured(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfigured, Action<string> otherwise)
    {
        if (this == Configured) onConfigured();
        else otherwise(Value);
    }
}
