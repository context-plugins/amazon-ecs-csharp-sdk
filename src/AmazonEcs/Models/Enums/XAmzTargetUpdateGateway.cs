using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGateway>))]
public sealed class XAmzTargetUpdateGateway : OpenStringEnum<XAmzTargetUpdateGateway>
{
    private XAmzTargetUpdateGateway(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGateway AmazonEc2ContainerServiceV20141113UpdateGateway = new(
        "AmazonEC2ContainerServiceV20141113.UpdateGateway");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateGateway => onAmazonEc2ContainerServiceV20141113UpdateGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateGateway, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateGateway) onAmazonEc2ContainerServiceV20141113UpdateGateway();
        else otherwise(Value);
    }
}
