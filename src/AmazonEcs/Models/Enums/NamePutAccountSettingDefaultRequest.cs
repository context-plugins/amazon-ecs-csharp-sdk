using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The resource name for which to modify the account setting. The following are the valid values for the account setting name. serviceLongArnFormat - When modified, the Amazon Resource Name (ARN) and resource ID format of the resource type for a specified user, role, or the root user for an account is affected. The opt-in and opt-out account setting must be set for each Amazon ECS resource separately. The ARN and resource ID format of a resource is defined by the opt-in status of the user or role that created the resource. You must turn on this setting to use Amazon ECS features such as resource
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NamePutAccountSettingDefaultRequest>))]
public sealed class NamePutAccountSettingDefaultRequest : OpenStringEnum<NamePutAccountSettingDefaultRequest>
{
    private NamePutAccountSettingDefaultRequest(string value) : base(value)
    {
    }

    public static readonly NamePutAccountSettingDefaultRequest ServiceLongArnFormat = new("serviceLongArnFormat");

    public static readonly NamePutAccountSettingDefaultRequest TaskLongArnFormat = new("taskLongArnFormat");

    public static readonly NamePutAccountSettingDefaultRequest ContainerInstanceLongArnFormat = new(
        "containerInstanceLongArnFormat");

    public static readonly NamePutAccountSettingDefaultRequest AwsvpcTrunking = new("awsvpcTrunking");

    public static readonly NamePutAccountSettingDefaultRequest ContainerInsights = new("containerInsights");

    public static readonly NamePutAccountSettingDefaultRequest FargateFipsMode = new("fargateFIPSMode");

    public static readonly NamePutAccountSettingDefaultRequest TagResourceAuthorization = new(
        "tagResourceAuthorization");

    public static readonly NamePutAccountSettingDefaultRequest FargateTaskRetirementWaitPeriod = new(
        "fargateTaskRetirementWaitPeriod");

    public static readonly NamePutAccountSettingDefaultRequest GuardDutyActivate = new("guardDutyActivate");

    public static readonly NamePutAccountSettingDefaultRequest DefaultLogDriverMode = new("defaultLogDriverMode");

    public static readonly NamePutAccountSettingDefaultRequest FargateEventWindows = new("fargateEventWindows");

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
