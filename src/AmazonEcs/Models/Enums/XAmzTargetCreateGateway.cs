using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateGateway>))]
public sealed class XAmzTargetCreateGateway : OpenStringEnum<XAmzTargetCreateGateway>
{
    private XAmzTargetCreateGateway(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateGateway AmazonEc2ContainerServiceV20141113CreateGateway = new(
        "AmazonEC2ContainerServiceV20141113.CreateGateway");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113CreateGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113CreateGateway => onAmazonEc2ContainerServiceV20141113CreateGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113CreateGateway, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113CreateGateway) onAmazonEc2ContainerServiceV20141113CreateGateway();
        else otherwise(Value);
    }
}
