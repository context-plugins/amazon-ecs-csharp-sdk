using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The name of the account setting you want to list the settings for.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameListAccountSettingsRequest>))]
public sealed class NameListAccountSettingsRequest : OpenStringEnum<NameListAccountSettingsRequest>
{
    private NameListAccountSettingsRequest(string value) : base(value)
    {
    }

    public static readonly NameListAccountSettingsRequest ServiceLongArnFormat = new("serviceLongArnFormat");

    public static readonly NameListAccountSettingsRequest TaskLongArnFormat = new("taskLongArnFormat");

    public static readonly NameListAccountSettingsRequest ContainerInstanceLongArnFormat = new(
        "containerInstanceLongArnFormat");

    public static readonly NameListAccountSettingsRequest AwsvpcTrunking = new("awsvpcTrunking");

    public static readonly NameListAccountSettingsRequest ContainerInsights = new("containerInsights");

    public static readonly NameListAccountSettingsRequest FargateFipsMode = new("fargateFIPSMode");

    public static readonly NameListAccountSettingsRequest TagResourceAuthorization = new("tagResourceAuthorization");

    public static readonly NameListAccountSettingsRequest FargateTaskRetirementWaitPeriod = new(
        "fargateTaskRetirementWaitPeriod");

    public static readonly NameListAccountSettingsRequest GuardDutyActivate = new("guardDutyActivate");

    public static readonly NameListAccountSettingsRequest DefaultLogDriverMode = new("defaultLogDriverMode");

    public static readonly NameListAccountSettingsRequest FargateEventWindows = new("fargateEventWindows");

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
