using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The PID namespace mode for the daemon. The valid values are none and shared. The default is none. If none is specified or no value is provided, the daemon runs with its own PID namespace, isolated from other tasks. If shared is specified, the daemon joins the host PID namespace, making it accessible to non-daemon tasks that use pidMode: "host" or other daemons that use pidMode: "shared".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PidMode>))]
public sealed class PidMode : OpenStringEnum<PidMode>
{
    private PidMode(string value) : base(value)
    {
    }

    public static readonly PidMode None = new("none");

    public static readonly PidMode Shared = new("shared");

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
