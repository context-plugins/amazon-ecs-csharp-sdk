using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The log level of the Service Connect proxy container. Set the log level to debug to collect more detailed proxy logs when you troubleshoot connectivity issues between services, and set it back to info when you finish. Debug logging increases the volume of logs that the proxy container writes. If you don't specify a log level, the default is info.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelEnum>))]
public sealed class LogLevelEnum : OpenStringEnum<LogLevelEnum>
{
    private LogLevelEnum(string value) : base(value)
    {
    }

    public static readonly LogLevelEnum Debug = new("debug");

    public static readonly LogLevelEnum Info = new("info");

    public TResult Match<TResult>(Func<TResult> onDebug, Func<TResult> onInfo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Debug => onDebug(),
            _ when this == Info => onInfo(),
            _ => otherwise(Value)
        };

    public void Match(Action onDebug, Action onInfo, Action<string> otherwise)
    {
        if (this == Debug) onDebug();
        else if (this == Info) onInfo();
        else otherwise(Value);
    }
}
