using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The process namespace to use for the containers in the task. The valid values are host or task. On Fargate for Linux containers, the only valid value is task. For example, monitoring sidecars might need pidMode to access information about other containers running in the same task. If host is specified, all containers within the tasks that specified the host PID mode on the same container instance share the same process namespace with the host Amazon EC2 instance. If task is specified, all containers within the specified task share the same process namespace. If no value is specified, the The d
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PidModeAmazonEc2ContainerServiceTaskDefinitionsApi>))]
public sealed class PidModeAmazonEc2ContainerServiceTaskDefinitionsApi : OpenStringEnum<PidModeAmazonEc2ContainerServiceTaskDefinitionsApi>
{
    private PidModeAmazonEc2ContainerServiceTaskDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly PidModeAmazonEc2ContainerServiceTaskDefinitionsApi Host = new("host");

    public static readonly PidModeAmazonEc2ContainerServiceTaskDefinitionsApi Task = new("task");

    public TResult Match<TResult>(Func<TResult> onHost, Func<TResult> onTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Host => onHost(),
            _ when this == Task => onTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onHost, Action onTask, Action<string> otherwise)
    {
        if (this == Host) onHost();
        else if (this == Task) onTask();
        else otherwise(Value);
    }
}
