using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDaemonTaskDefinition>))]
public sealed class XAmzTargetDescribeDaemonTaskDefinition : OpenStringEnum<XAmzTargetDescribeDaemonTaskDefinition>
{
    private XAmzTargetDescribeDaemonTaskDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDaemonTaskDefinition AmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition = new(
        "AmazonEC2ContainerServiceV20141113.DescribeDaemonTaskDefinition");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition => onAmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition) onAmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition();
        else otherwise(Value);
    }
}
