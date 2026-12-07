using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The Amazon ECS resource name.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameSetting>))]
public sealed class NameSetting : OpenStringEnum<NameSetting>
{
    private NameSetting(string value) : base(value)
    {
    }

    public static readonly NameSetting ServiceLongArnFormat = new("serviceLongArnFormat");

    public static readonly NameSetting TaskLongArnFormat = new("taskLongArnFormat");

    public static readonly NameSetting ContainerInstanceLongArnFormat = new("containerInstanceLongArnFormat");

    public static readonly NameSetting AwsvpcTrunking = new("awsvpcTrunking");

    public static readonly NameSetting ContainerInsights = new("containerInsights");

    public static readonly NameSetting FargateFipsMode = new("fargateFIPSMode");

    public static readonly NameSetting TagResourceAuthorization = new("tagResourceAuthorization");

    public static readonly NameSetting FargateTaskRetirementWaitPeriod = new("fargateTaskRetirementWaitPeriod");

    public static readonly NameSetting GuardDutyActivate = new("guardDutyActivate");

    public static readonly NameSetting DefaultLogDriverMode = new("defaultLogDriverMode");

    public static readonly NameSetting FargateEventWindows = new("fargateEventWindows");

    public TResult Match<TResult>(Func<TResult> onServiceLongArnFormat,
        Func<TResult> onTaskLongArnFormat,
        Func<TResult> onContainerInstanceLongArnFormat,
        Func<TResult> onAwsvpcTrunking,
        Func<TResult> onContainerInsights,
        Func<TResult> onFargateFipsMode,
        Func<TResult> onTagResourceAuthorization,
        Func<TResult> onFargateTaskRetirementWaitPeriod,
        Func<TResult> onGuardDutyActivate,
        Func<TResult> onDefaultLogDriverMode,
        Func<TResult> onFargateEventWindows,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceLongArnFormat => onServiceLongArnFormat(),
            _ when this == TaskLongArnFormat => onTaskLongArnFormat(),
            _ when this == ContainerInstanceLongArnFormat => onContainerInstanceLongArnFormat(),
            _ when this == AwsvpcTrunking => onAwsvpcTrunking(),
            _ when this == ContainerInsights => onContainerInsights(),
            _ when this == FargateFipsMode => onFargateFipsMode(),
            _ when this == TagResourceAuthorization => onTagResourceAuthorization(),
            _ when this == FargateTaskRetirementWaitPeriod => onFargateTaskRetirementWaitPeriod(),
            _ when this == GuardDutyActivate => onGuardDutyActivate(),
            _ when this == DefaultLogDriverMode => onDefaultLogDriverMode(),
            _ when this == FargateEventWindows => onFargateEventWindows(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceLongArnFormat,
        Action onTaskLongArnFormat,
        Action onContainerInstanceLongArnFormat,
        Action onAwsvpcTrunking,
        Action onContainerInsights,
        Action onFargateFipsMode,
        Action onTagResourceAuthorization,
        Action onFargateTaskRetirementWaitPeriod,
        Action onGuardDutyActivate,
        Action onDefaultLogDriverMode,
        Action onFargateEventWindows,
        Action<string> otherwise)
    {
        if (this == ServiceLongArnFormat) onServiceLongArnFormat();
        else if (this == TaskLongArnFormat) onTaskLongArnFormat();
        else if (this == ContainerInstanceLongArnFormat) onContainerInstanceLongArnFormat();
        else if (this == AwsvpcTrunking) onAwsvpcTrunking();
        else if (this == ContainerInsights) onContainerInsights();
        else if (this == FargateFipsMode) onFargateFipsMode();
        else if (this == TagResourceAuthorization) onTagResourceAuthorization();
        else if (this == FargateTaskRetirementWaitPeriod) onFargateTaskRetirementWaitPeriod();
        else if (this == GuardDutyActivate) onGuardDutyActivate();
        else if (this == DefaultLogDriverMode) onDefaultLogDriverMode();
        else if (this == FargateEventWindows) onFargateEventWindows();
        else otherwise(Value);
    }
}
