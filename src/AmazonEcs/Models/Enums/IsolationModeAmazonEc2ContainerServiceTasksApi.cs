using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The isolation mode that the task runs in. This value mirrors the isolationMode that was set in the task definition's TrustedExecutionConfiguration. SHARED: The task shares the underlying Amazon EC2 instance with other tasks. This is the default isolation mode. ISOLATED_SANDBOX: The task runs in its own Nitro Sandbox, which is a lightweight virtual machine that is isolated by the Amazon Web Services Nitro System. Each task's sandbox is isolated from every other task's sandbox on the same Amazon EC2 instance, so one task can't access another task's memory or storage. For more information, see Is
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IsolationModeAmazonEc2ContainerServiceTasksApi>))]
public sealed class IsolationModeAmazonEc2ContainerServiceTasksApi : OpenStringEnum<IsolationModeAmazonEc2ContainerServiceTasksApi>
{
    private IsolationModeAmazonEc2ContainerServiceTasksApi(string value) : base(value)
    {
    }

    public static readonly IsolationModeAmazonEc2ContainerServiceTasksApi Shared = new("SHARED");

    public static readonly IsolationModeAmazonEc2ContainerServiceTasksApi IsolatedSandbox = new("ISOLATED_SANDBOX");

    public static readonly IsolationModeAmazonEc2ContainerServiceTasksApi ConfidentialSandbox = new(
        "CONFIDENTIAL_SANDBOX");

    public TResult Match<TResult>(Func<TResult> onShared,
        Func<TResult> onIsolatedSandbox,
        Func<TResult> onConfidentialSandbox,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shared => onShared(),
            _ when this == IsolatedSandbox => onIsolatedSandbox(),
            _ when this == ConfidentialSandbox => onConfidentialSandbox(),
            _ => otherwise(Value)
        };

    public void Match(Action onShared, Action onIsolatedSandbox, Action onConfidentialSandbox, Action<string> otherwise)
    {
        if (this == Shared) onShared();
        else if (this == IsolatedSandbox) onIsolatedSandbox();
        else if (this == ConfidentialSandbox) onConfidentialSandbox();
        else otherwise(Value);
    }
}
