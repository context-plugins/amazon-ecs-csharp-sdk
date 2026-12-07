using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDaemon>))]
public sealed class XAmzTargetDescribeDaemon : OpenStringEnum<XAmzTargetDescribeDaemon>
{
    private XAmzTargetDescribeDaemon(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDaemon AmazonEc2ContainerServiceV20141113DescribeDaemon = new(
        "AmazonEC2ContainerServiceV20141113.DescribeDaemon");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeDaemon,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeDaemon => onAmazonEc2ContainerServiceV20141113DescribeDaemon(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeDaemon, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeDaemon) onAmazonEc2ContainerServiceV20141113DescribeDaemon();
        else otherwise(Value);
    }
}
