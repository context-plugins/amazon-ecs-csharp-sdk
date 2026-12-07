using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The dependency condition of the container. The following are the available conditions and their behavior: START - This condition emulates the behavior of links and volumes today. It validates that a dependent container is started before permitting other containers to start. COMPLETE - This condition validates that a dependent container runs to completion (exits) before permitting other containers to start. This can be useful for nonessential containers that run a script and then exit. This condition can't be set on an essential container. SUCCESS - This condition is the same as COMPLETE, but i
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Condition>))]
public sealed class Condition : OpenStringEnum<Condition>
{
    private Condition(string value) : base(value)
    {
    }

    public static readonly Condition Start = new("START");

    public static readonly Condition Complete = new("COMPLETE");

    public static readonly Condition Success = new("SUCCESS");

    public static readonly Condition Healthy = new("HEALTHY");

    public TResult Match<TResult>(Func<TResult> onStart,
        Func<TResult> onComplete,
        Func<TResult> onSuccess,
        Func<TResult> onHealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Start => onStart(),
            _ when this == Complete => onComplete(),
            _ when this == Success => onSuccess(),
            _ when this == Healthy => onHealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onStart, Action onComplete, Action onSuccess, Action onHealthy, Action<string> otherwise)
    {
        if (this == Start) onStart();
        else if (this == Complete) onComplete();
        else if (this == Success) onSuccess();
        else if (this == Healthy) onHealthy();
        else otherwise(Value);
    }
}
