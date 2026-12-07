using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteExpressGatewayService>))]
public sealed class XAmzTargetDeleteExpressGatewayService : OpenStringEnum<XAmzTargetDeleteExpressGatewayService>
{
    private XAmzTargetDeleteExpressGatewayService(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteExpressGatewayService AmazonEc2ContainerServiceV20141113DeleteExpressGatewayService = new(
        "AmazonEC2ContainerServiceV20141113.DeleteExpressGatewayService");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteExpressGatewayService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteExpressGatewayService => onAmazonEc2ContainerServiceV20141113DeleteExpressGatewayService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteExpressGatewayService, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteExpressGatewayService) onAmazonEc2ContainerServiceV20141113DeleteExpressGatewayService();
        else otherwise(Value);
    }
}
