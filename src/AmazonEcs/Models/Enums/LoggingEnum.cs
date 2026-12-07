using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The log setting to use for redirecting logs for your execute command results. The following log settings are available. NONE: The execute command session is not logged. DEFAULT: The awslogs configuration in the task definition is used. If no logging parameter is specified, it defaults to this value. If no awslogs log driver is configured in the task definition, the output won't be logged. OVERRIDE: Specify the logging details as a part of logConfiguration. If the OVERRIDE logging option is specified, the logConfiguration is required.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LoggingEnum>))]
public sealed class LoggingEnum : OpenStringEnum<LoggingEnum>
{
    private LoggingEnum(string value) : base(value)
    {
    }

    public static readonly LoggingEnum None = new("NONE");

    public static readonly LoggingEnum Default = new("DEFAULT");

    public static readonly LoggingEnum Override = new("OVERRIDE");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onDefault,
        Func<TResult> onOverride,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Default => onDefault(),
            _ when this == Override => onOverride(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onDefault, Action onOverride, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Default) onDefault();
        else if (this == Override) onOverride();
        else otherwise(Value);
    }
}
