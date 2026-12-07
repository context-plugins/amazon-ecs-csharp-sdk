using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The IPC namespace mode for the daemon. The valid values are none and shared. The default is none. If none is specified or no value is provided, the daemon runs with its own IPC namespace, isolated from other tasks. If shared is specified, the daemon joins the host IPC namespace, making it accessible to non-daemon tasks that use ipcMode: "host" or other daemons that use ipcMode: "shared".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpcMode>))]
public sealed class IpcMode : OpenStringEnum<IpcMode>
{
    private IpcMode(string value) : base(value)
    {
    }

    public static readonly IpcMode None = new("none");

    public static readonly IpcMode Shared = new("shared");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onShared, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Shared => onShared(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onShared, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Shared) onShared();
        else otherwise(Value);
    }
}
