using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The scope for the Docker volume that determines its lifecycle. Docker volumes that are scoped to a task are automatically provisioned when the task starts and destroyed when the task stops. Docker volumes that are scoped as shared persist after the task stops.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope Task = new("task");

    public static readonly Scope Shared = new("shared");

    public TResult Match<TResult>(Func<TResult> onTask, Func<TResult> onShared, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Task => onTask(),
            _ when this == Shared => onShared(),
            _ => otherwise(Value)
        };

    public void Match(Action onTask, Action onShared, Action<string> otherwise)
    {
        if (this == Task) onTask();
        else if (this == Shared) onShared();
        else otherwise(Value);
    }
}
