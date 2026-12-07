using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The IPC resource namespace to use for the containers in the task. The valid values are host, task, or none. If host is specified, then all containers within the tasks that specified the host IPC mode on the same container instance share the same IPC resources with the host Amazon EC2 instance. If task is specified, all containers within the specified task share the same IPC resources. If none is specified, then IPC resources within the containers of a task are private and not shared with other containers in a task or on the container instance. If no value is specified, then the IPC resource na
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpcModeAmazonEc2ContainerServiceTaskDefinitionsApi>))]
public sealed class IpcModeAmazonEc2ContainerServiceTaskDefinitionsApi : OpenStringEnum<IpcModeAmazonEc2ContainerServiceTaskDefinitionsApi>
{
    private IpcModeAmazonEc2ContainerServiceTaskDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly IpcModeAmazonEc2ContainerServiceTaskDefinitionsApi Host = new("host");

    public static readonly IpcModeAmazonEc2ContainerServiceTaskDefinitionsApi Task = new("task");

    public static readonly IpcModeAmazonEc2ContainerServiceTaskDefinitionsApi None = new("none");

    public TResult Match<TResult>(Func<TResult> onHost,
        Func<TResult> onTask,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Host => onHost(),
            _ when this == Task => onTask(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onHost, Action onTask, Action onNone, Action<string> otherwise)
    {
        if (this == Host) onHost();
        else if (this == Task) onTask();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
