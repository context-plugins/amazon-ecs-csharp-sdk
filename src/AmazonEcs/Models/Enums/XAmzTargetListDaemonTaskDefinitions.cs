using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDaemonTaskDefinitions>))]
public sealed class XAmzTargetListDaemonTaskDefinitions : OpenStringEnum<XAmzTargetListDaemonTaskDefinitions>
{
    private XAmzTargetListDaemonTaskDefinitions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDaemonTaskDefinitions AmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions = new(
        "AmazonEC2ContainerServiceV20141113.ListDaemonTaskDefinitions");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions => onAmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions) onAmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions();
        else otherwise(Value);
    }
}
