using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi>
{
    private XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi AmazonEc2ContainerServiceV20141113CreateExpressGatewayService = new(
        "AmazonEC2ContainerServiceV20141113.CreateExpressGatewayService");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113CreateExpressGatewayService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113CreateExpressGatewayService => onAmazonEc2ContainerServiceV20141113CreateExpressGatewayService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113CreateExpressGatewayService, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113CreateExpressGatewayService) onAmazonEc2ContainerServiceV20141113CreateExpressGatewayService();
        else otherwise(Value);
    }
}
