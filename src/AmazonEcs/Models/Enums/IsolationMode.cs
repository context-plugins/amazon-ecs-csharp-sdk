using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The isolation mode for tasks that use this task definition. The isolation mode determines how a task is isolated from other tasks on the same Amazon EC2 instance. SHARED: The task shares the underlying Amazon EC2 instance with other tasks. This is the default isolation mode. ISOLATED_SANDBOX: The task runs in its own Nitro Sandbox, which is a lightweight virtual machine that is isolated by the Amazon Web Services Nitro System. Each task's sandbox is isolated from every other task's sandbox on the same Amazon EC2 instance, so one task can't access another task's memory or storage. For more info
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IsolationMode>))]
public sealed class IsolationMode : OpenStringEnum<IsolationMode>
{
    private IsolationMode(string value) : base(value)
    {
    }

    public static readonly IsolationMode Shared = new("SHARED");

    public static readonly IsolationMode IsolatedSandbox = new("ISOLATED_SANDBOX");

    public static readonly IsolationMode ConfidentialSandbox = new("CONFIDENTIAL_SANDBOX");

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
