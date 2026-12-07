using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of the ulimit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi>))]
public sealed class NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi : OpenStringEnum<NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi>
{
    private NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi(string value) : base(value)
    {
    }

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Core = new("core");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Cpu = new("cpu");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Data = new("data");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Fsize = new("fsize");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Locks = new("locks");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Memlock = new("memlock");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Msgqueue = new("msgqueue");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Nice = new("nice");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Nofile = new("nofile");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Nproc = new("nproc");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Rss = new("rss");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Rtprio = new("rtprio");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Rttime = new("rttime");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Sigpending = new("sigpending");

    public static readonly NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Stack = new("stack");

    public TResult Match<TResult>(Func<TResult> onCore,
        Func<TResult> onCpu,
        Func<TResult> onData,
        Func<TResult> onFsize,
        Func<TResult> onLocks,
        Func<TResult> onMemlock,
        Func<TResult> onMsgqueue,
        Func<TResult> onNice,
        Func<TResult> onNofile,
        Func<TResult> onNproc,
        Func<TResult> onRss,
        Func<TResult> onRtprio,
        Func<TResult> onRttime,
        Func<TResult> onSigpending,
        Func<TResult> onStack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Core => onCore(),
            _ when this == Cpu => onCpu(),
            _ when this == Data => onData(),
            _ when this == Fsize => onFsize(),
            _ when this == Locks => onLocks(),
            _ when this == Memlock => onMemlock(),
            _ when this == Msgqueue => onMsgqueue(),
            _ when this == Nice => onNice(),
            _ when this == Nofile => onNofile(),
            _ when this == Nproc => onNproc(),
            _ when this == Rss => onRss(),
            _ when this == Rtprio => onRtprio(),
            _ when this == Rttime => onRttime(),
            _ when this == Sigpending => onSigpending(),
            _ when this == Stack => onStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onCore,
        Action onCpu,
        Action onData,
        Action onFsize,
        Action onLocks,
        Action onMemlock,
        Action onMsgqueue,
        Action onNice,
        Action onNofile,
        Action onNproc,
        Action onRss,
        Action onRtprio,
        Action onRttime,
        Action onSigpending,
        Action onStack,
        Action<string> otherwise)
    {
        if (this == Core) onCore();
        else if (this == Cpu) onCpu();
        else if (this == Data) onData();
        else if (this == Fsize) onFsize();
        else if (this == Locks) onLocks();
        else if (this == Memlock) onMemlock();
        else if (this == Msgqueue) onMsgqueue();
        else if (this == Nice) onNice();
        else if (this == Nofile) onNofile();
        else if (this == Nproc) onNproc();
        else if (this == Rss) onRss();
        else if (this == Rtprio) onRtprio();
        else if (this == Rttime) onRttime();
        else if (this == Sigpending) onSigpending();
        else if (this == Stack) onStack();
        else otherwise(Value);
    }
}
