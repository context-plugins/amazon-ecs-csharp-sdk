using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of container instance health status that was verified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonEc2ContainerServiceContainerInstancesApi>))]
public sealed class TypeAmazonEc2ContainerServiceContainerInstancesApi : OpenStringEnum<TypeAmazonEc2ContainerServiceContainerInstancesApi>
{
    private TypeAmazonEc2ContainerServiceContainerInstancesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonEc2ContainerServiceContainerInstancesApi ContainerRuntime = new(
        "CONTAINER_RUNTIME");

    public static readonly TypeAmazonEc2ContainerServiceContainerInstancesApi AcceleratedCompute = new(
        "ACCELERATED_COMPUTE");

    public static readonly TypeAmazonEc2ContainerServiceContainerInstancesApi Daemon = new("DAEMON");

    public static readonly TypeAmazonEc2ContainerServiceContainerInstancesApi AgentConnectivity = new(
        "AGENT_CONNECTIVITY");

    public TResult Match<TResult>(Func<TResult> onContainerRuntime,
        Func<TResult> onAcceleratedCompute,
        Func<TResult> onDaemon,
        Func<TResult> onAgentConnectivity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContainerRuntime => onContainerRuntime(),
            _ when this == AcceleratedCompute => onAcceleratedCompute(),
            _ when this == Daemon => onDaemon(),
            _ when this == AgentConnectivity => onAgentConnectivity(),
            _ => otherwise(Value)
        };

    public void Match(Action onContainerRuntime,
        Action onAcceleratedCompute,
        Action onDaemon,
        Action onAgentConnectivity,
        Action<string> otherwise)
    {
        if (this == ContainerRuntime) onContainerRuntime();
        else if (this == AcceleratedCompute) onAcceleratedCompute();
        else if (this == Daemon) onDaemon();
        else if (this == AgentConnectivity) onAgentConnectivity();
        else otherwise(Value);
    }
}
