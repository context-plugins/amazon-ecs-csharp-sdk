using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The log driver to use for the container. For tasks on Fargate, the supported log drivers are awslogs, splunk, and awsfirelens. For tasks hosted on Amazon EC2 instances, the supported log drivers are awslogs, fluentd, gelf, json-file, journald, syslog, splunk, and awsfirelens. For tasks on Amazon ECS Managed Instances, the supported log drivers are awslogs, splunk, awsfirelens, and json-file. For more information about using the awslogs log driver, see Send Amazon ECS logs to CloudWatch in the Amazon Elastic Container Service Developer Guide. For more information about using the awsfirelens log
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogDriver>))]
public sealed class LogDriver : OpenStringEnum<LogDriver>
{
    private LogDriver(string value) : base(value)
    {
    }

    public static readonly LogDriver JsonFile = new("json-file");

    public static readonly LogDriver Syslog = new("syslog");

    public static readonly LogDriver Journald = new("journald");

    public static readonly LogDriver Gelf = new("gelf");

    public static readonly LogDriver Fluentd = new("fluentd");

    public static readonly LogDriver Awslogs = new("awslogs");

    public static readonly LogDriver Splunk = new("splunk");

    public static readonly LogDriver Awsfirelens = new("awsfirelens");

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
