using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi>
{
    private XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi AmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition = new(
        "AmazonEC2ContainerServiceV20141113.DeleteDaemonTaskDefinition");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition => onAmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition) onAmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition();
        else otherwise(Value);
    }
}
