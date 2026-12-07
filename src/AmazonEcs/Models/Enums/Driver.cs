using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The log driver whose log files the volume contains. The only supported value is json-file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Driver>))]
public sealed class Driver : OpenStringEnum<Driver>
{
    private Driver(string value) : base(value)
    {
    }

    public static readonly Driver JsonFile = new("json-file");

    public static readonly Driver Syslog = new("syslog");

    public static readonly Driver Journald = new("journald");

    public static readonly Driver Gelf = new("gelf");

    public static readonly Driver Fluentd = new("fluentd");

    public static readonly Driver Awslogs = new("awslogs");

    public static readonly Driver Splunk = new("splunk");

    public static readonly Driver Awsfirelens = new("awsfirelens");

    public TResult Match<TResult>(Func<TResult> onJsonFile,
        Func<TResult> onSyslog,
        Func<TResult> onJournald,
        Func<TResult> onGelf,
        Func<TResult> onFluentd,
        Func<TResult> onAwslogs,
        Func<TResult> onSplunk,
        Func<TResult> onAwsfirelens,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == JsonFile => onJsonFile(),
            _ when this == Syslog => onSyslog(),
            _ when this == Journald => onJournald(),
            _ when this == Gelf => onGelf(),
            _ when this == Fluentd => onFluentd(),
            _ when this == Awslogs => onAwslogs(),
            _ when this == Splunk => onSplunk(),
            _ when this == Awsfirelens => onAwsfirelens(),
            _ => otherwise(Value)
        };

    public void Match(Action onJsonFile,
        Action onSyslog,
        Action onJournald,
        Action onGelf,
        Action onFluentd,
        Action onAwslogs,
        Action onSplunk,
        Action onAwsfirelens,
        Action<string> otherwise)
    {
        if (this == JsonFile) onJsonFile();
        else if (this == Syslog) onSyslog();
        else if (this == Journald) onJournald();
        else if (this == Gelf) onGelf();
        else if (this == Fluentd) onFluentd();
        else if (this == Awslogs) onAwslogs();
        else if (this == Splunk) onSplunk();
        else if (this == Awsfirelens) onAwsfirelens();
        else otherwise(Value);
    }
}
