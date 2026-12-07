using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCluster>))]
public sealed class XAmzTargetDeleteCluster : OpenStringEnum<XAmzTargetDeleteCluster>
{
    private XAmzTargetDeleteCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCluster AmazonEc2ContainerServiceV20141113DeleteCluster = new(
        "AmazonEC2ContainerServiceV20141113.DeleteCluster");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteCluster => onAmazonEc2ContainerServiceV20141113DeleteCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteCluster, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteCluster) onAmazonEc2ContainerServiceV20141113DeleteCluster();
        else otherwise(Value);
    }
}
