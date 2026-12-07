using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceGatewayApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceGatewayApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceGatewayApi>
{
    private XAmzTargetAmazonEc2ContainerServiceGatewayApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceGatewayApi AmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster = new(
        "AmazonEC2ContainerServiceV20141113.AssociateGatewayWithCluster");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster => onAmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster) onAmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster();
        else otherwise(Value);
    }
}
