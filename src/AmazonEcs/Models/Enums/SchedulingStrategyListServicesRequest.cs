using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The scheduling strategy to use when filtering the ListServices results.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SchedulingStrategyListServicesRequest>))]
public sealed class SchedulingStrategyListServicesRequest : OpenStringEnum<SchedulingStrategyListServicesRequest>
{
    private SchedulingStrategyListServicesRequest(string value) : base(value)
    {
    }

    public static readonly SchedulingStrategyListServicesRequest Replica = new("REPLICA");

    public static readonly SchedulingStrategyListServicesRequest Daemon = new("DAEMON");

    public TResult Match<TResult>(Func<TResult> onReplica, Func<TResult> onDaemon, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Replica => onReplica(),
            _ when this == Daemon => onDaemon(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplica, Action onDaemon, Action<string> otherwise)
    {
        if (this == Replica) onReplica();
        else if (this == Daemon) onDaemon();
        else otherwise(Value);
    }
}
