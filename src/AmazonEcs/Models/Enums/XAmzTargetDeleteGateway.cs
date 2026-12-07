using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteGateway>))]
public sealed class XAmzTargetDeleteGateway : OpenStringEnum<XAmzTargetDeleteGateway>
{
    private XAmzTargetDeleteGateway(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteGateway AmazonEc2ContainerServiceV20141113DeleteGateway = new(
        "AmazonEC2ContainerServiceV20141113.DeleteGateway");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteGateway => onAmazonEc2ContainerServiceV20141113DeleteGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteGateway, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteGateway) onAmazonEc2ContainerServiceV20141113DeleteGateway();
        else otherwise(Value);
    }
}
