using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The Docker networking mode to use for the containers in the task. The valid values are none, bridge, awsvpc, and host. If no network mode is specified, the default is bridge. For Amazon ECS tasks on Fargate, the awsvpc network mode is required. For Amazon ECS tasks on Amazon EC2 Linux instances, any network mode can be used. For Amazon ECS tasks on Amazon EC2 Windows instances, &amp;lt;default&amp;gt; or awsvpc can be used. If the network mode is set to none, you cannot specify port mappings in your container definitions, and the tasks containers do not have external connectivity. The host and awsvpc
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkMode>))]
public sealed class NetworkMode : OpenStringEnum<NetworkMode>
{
    private NetworkMode(string value) : base(value)
    {
    }

    public static readonly NetworkMode Bridge = new("bridge");

    public static readonly NetworkMode Host = new("host");

    public static readonly NetworkMode Awsvpc = new("awsvpc");

    public static readonly NetworkMode None = new("none");

    public TResult Match<TResult>(Func<TResult> onBridge,
        Func<TResult> onHost,
        Func<TResult> onAwsvpc,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bridge => onBridge(),
            _ when this == Host => onHost(),
            _ when this == Awsvpc => onAwsvpc(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBridge, Action onHost, Action onAwsvpc, Action onNone, Action<string> otherwise)
    {
        if (this == Bridge) onBridge();
        else if (this == Host) onHost();
        else if (this == Awsvpc) onAwsvpc();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
