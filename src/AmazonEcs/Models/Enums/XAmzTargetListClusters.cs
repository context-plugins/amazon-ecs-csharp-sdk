using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListClusters>))]
public sealed class XAmzTargetListClusters : OpenStringEnum<XAmzTargetListClusters>
{
    private XAmzTargetListClusters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListClusters AmazonEc2ContainerServiceV20141113ListClusters = new(
        "AmazonEC2ContainerServiceV20141113.ListClusters");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListClusters,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListClusters => onAmazonEc2ContainerServiceV20141113ListClusters(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListClusters, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113ListClusters) onAmazonEc2ContainerServiceV20141113ListClusters();
        else otherwise(Value);
    }
}
