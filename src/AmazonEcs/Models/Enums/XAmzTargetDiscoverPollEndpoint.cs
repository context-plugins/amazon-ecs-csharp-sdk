using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDiscoverPollEndpoint>))]
public sealed class XAmzTargetDiscoverPollEndpoint : OpenStringEnum<XAmzTargetDiscoverPollEndpoint>
{
    private XAmzTargetDiscoverPollEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDiscoverPollEndpoint AmazonEc2ContainerServiceV20141113DiscoverPollEndpoint = new(
        "AmazonEC2ContainerServiceV20141113.DiscoverPollEndpoint");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DiscoverPollEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DiscoverPollEndpoint => onAmazonEc2ContainerServiceV20141113DiscoverPollEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DiscoverPollEndpoint, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DiscoverPollEndpoint) onAmazonEc2ContainerServiceV20141113DiscoverPollEndpoint();
        else otherwise(Value);
    }
}
