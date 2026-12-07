using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeExpressGatewayService>))]
public sealed class XAmzTargetDescribeExpressGatewayService : OpenStringEnum<XAmzTargetDescribeExpressGatewayService>
{
    private XAmzTargetDescribeExpressGatewayService(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeExpressGatewayService AmazonEc2ContainerServiceV20141113DescribeExpressGatewayService = new(
        "AmazonEC2ContainerServiceV20141113.DescribeExpressGatewayService");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeExpressGatewayService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeExpressGatewayService => onAmazonEc2ContainerServiceV20141113DescribeExpressGatewayService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeExpressGatewayService,
        Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeExpressGatewayService) onAmazonEc2ContainerServiceV20141113DescribeExpressGatewayService();
        else otherwise(Value);
    }
}
