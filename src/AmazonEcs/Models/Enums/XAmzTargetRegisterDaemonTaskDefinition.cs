using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterDaemonTaskDefinition>))]
public sealed class XAmzTargetRegisterDaemonTaskDefinition : OpenStringEnum<XAmzTargetRegisterDaemonTaskDefinition>
{
    private XAmzTargetRegisterDaemonTaskDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterDaemonTaskDefinition AmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition = new(
        "AmazonEC2ContainerServiceV20141113.RegisterDaemonTaskDefinition");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition => onAmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition) onAmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition();
        else otherwise(Value);
    }
}
