using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDaemonRevisions>))]
public sealed class XAmzTargetDescribeDaemonRevisions : OpenStringEnum<XAmzTargetDescribeDaemonRevisions>
{
    private XAmzTargetDescribeDaemonRevisions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDaemonRevisions AmazonEc2ContainerServiceV20141113DescribeDaemonRevisions = new(
        "AmazonEC2ContainerServiceV20141113.DescribeDaemonRevisions");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeDaemonRevisions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeDaemonRevisions => onAmazonEc2ContainerServiceV20141113DescribeDaemonRevisions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeDaemonRevisions, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeDaemonRevisions) onAmazonEc2ContainerServiceV20141113DescribeDaemonRevisions();
        else otherwise(Value);
    }
}
