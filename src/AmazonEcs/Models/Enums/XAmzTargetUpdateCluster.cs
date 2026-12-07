using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCluster>))]
public sealed class XAmzTargetUpdateCluster : OpenStringEnum<XAmzTargetUpdateCluster>
{
    private XAmzTargetUpdateCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCluster AmazonEc2ContainerServiceV20141113UpdateCluster = new(
        "AmazonEC2ContainerServiceV20141113.UpdateCluster");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateCluster => onAmazonEc2ContainerServiceV20141113UpdateCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateCluster, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateCluster) onAmazonEc2ContainerServiceV20141113UpdateCluster();
        else otherwise(Value);
    }
}
