using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The scheduling strategy to use for the service. For more information, see Services. There are two service scheduler strategies available: REPLICA-The replica scheduling strategy places and maintains the desired number of tasks across your cluster. By default, the service scheduler spreads tasks across Availability Zones. You can use task placement strategies and constraints to customize task placement decisions. This scheduler strategy is required if the service uses the CODE_DEPLOY or EXTERNAL deployment controller types. DAEMON-The daemon scheduling strategy deploys exactly one task on each
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SchedulingStrategy>))]
public sealed class SchedulingStrategy : OpenStringEnum<SchedulingStrategy>
{
    private SchedulingStrategy(string value) : base(value)
    {
    }

    public static readonly SchedulingStrategy Replica = new("REPLICA");

    public static readonly SchedulingStrategy Daemon = new("DAEMON");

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
