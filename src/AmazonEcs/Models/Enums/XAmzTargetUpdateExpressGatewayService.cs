using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateExpressGatewayService>))]
public sealed class XAmzTargetUpdateExpressGatewayService : OpenStringEnum<XAmzTargetUpdateExpressGatewayService>
{
    private XAmzTargetUpdateExpressGatewayService(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateExpressGatewayService AmazonEc2ContainerServiceV20141113UpdateExpressGatewayService = new(
        "AmazonEC2ContainerServiceV20141113.UpdateExpressGatewayService");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateExpressGatewayService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateExpressGatewayService => onAmazonEc2ContainerServiceV20141113UpdateExpressGatewayService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateExpressGatewayService, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateExpressGatewayService) onAmazonEc2ContainerServiceV20141113UpdateExpressGatewayService();
        else otherwise(Value);
    }
}
