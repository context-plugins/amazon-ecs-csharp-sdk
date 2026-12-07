using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceClustersApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceClustersApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceClustersApi>
{
    private XAmzTargetAmazonEc2ContainerServiceClustersApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceClustersApi AmazonEc2ContainerServiceV20141113CreateCluster = new(
        "AmazonEC2ContainerServiceV20141113.CreateCluster");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113CreateCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113CreateCluster => onAmazonEc2ContainerServiceV20141113CreateCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113CreateCluster, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113CreateCluster) onAmazonEc2ContainerServiceV20141113CreateCluster();
        else otherwise(Value);
    }
}
