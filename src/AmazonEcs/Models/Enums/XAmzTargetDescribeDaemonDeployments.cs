using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDaemonDeployments>))]
public sealed class XAmzTargetDescribeDaemonDeployments : OpenStringEnum<XAmzTargetDescribeDaemonDeployments>
{
    private XAmzTargetDescribeDaemonDeployments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDaemonDeployments AmazonEc2ContainerServiceV20141113DescribeDaemonDeployments = new(
        "AmazonEC2ContainerServiceV20141113.DescribeDaemonDeployments");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeDaemonDeployments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeDaemonDeployments => onAmazonEc2ContainerServiceV20141113DescribeDaemonDeployments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeDaemonDeployments, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeDaemonDeployments) onAmazonEc2ContainerServiceV20141113DescribeDaemonDeployments();
        else otherwise(Value);
    }
}
