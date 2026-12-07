using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The stop code indicating why a task was stopped. The stoppedReason might contain additional details. For more information about stop code, see Stopped tasks error codes in the Amazon ECS Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StopCode>))]
public sealed class StopCode : OpenStringEnum<StopCode>
{
    private StopCode(string value) : base(value)
    {
    }

    public static readonly StopCode TaskFailedToStart = new("TaskFailedToStart");

    public static readonly StopCode EssentialContainerExited = new("EssentialContainerExited");

    public static readonly StopCode UserInitiated = new("UserInitiated");

    public static readonly StopCode ServiceSchedulerInitiated = new("ServiceSchedulerInitiated");

    public static readonly StopCode SpotInterruption = new("SpotInterruption");

    public static readonly StopCode TerminationNotice = new("TerminationNotice");

    public static readonly StopCode InfrastructureHealth = new("InfrastructureHealth");

    public TResult Match<TResult>(Func<TResult> onTaskFailedToStart,
        Func<TResult> onEssentialContainerExited,
        Func<TResult> onUserInitiated,
        Func<TResult> onServiceSchedulerInitiated,
        Func<TResult> onSpotInterruption,
        Func<TResult> onTerminationNotice,
        Func<TResult> onInfrastructureHealth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TaskFailedToStart => onTaskFailedToStart(),
            _ when this == EssentialContainerExited => onEssentialContainerExited(),
            _ when this == UserInitiated => onUserInitiated(),
            _ when this == ServiceSchedulerInitiated => onServiceSchedulerInitiated(),
            _ when this == SpotInterruption => onSpotInterruption(),
            _ when this == TerminationNotice => onTerminationNotice(),
            _ when this == InfrastructureHealth => onInfrastructureHealth(),
            _ => otherwise(Value)
        };

    public void Match(Action onTaskFailedToStart,
        Action onEssentialContainerExited,
        Action onUserInitiated,
        Action onServiceSchedulerInitiated,
        Action onSpotInterruption,
        Action onTerminationNotice,
        Action onInfrastructureHealth,
        Action<string> otherwise)
    {
        if (this == TaskFailedToStart) onTaskFailedToStart();
        else if (this == EssentialContainerExited) onEssentialContainerExited();
        else if (this == UserInitiated) onUserInitiated();
        else if (this == ServiceSchedulerInitiated) onServiceSchedulerInitiated();
        else if (this == SpotInterruption) onSpotInterruption();
        else if (this == TerminationNotice) onTerminationNotice();
        else if (this == InfrastructureHealth) onInfrastructureHealth();
        else otherwise(Value);
    }
}
