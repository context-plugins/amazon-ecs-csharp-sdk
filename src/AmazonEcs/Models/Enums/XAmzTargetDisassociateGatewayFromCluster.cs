using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateGatewayFromCluster>))]
public sealed class XAmzTargetDisassociateGatewayFromCluster : OpenStringEnum<XAmzTargetDisassociateGatewayFromCluster>
{
    private XAmzTargetDisassociateGatewayFromCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateGatewayFromCluster AmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster = new(
        "AmazonEC2ContainerServiceV20141113.DisassociateGatewayFromCluster");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster => onAmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster,
        Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster) onAmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster();
        else otherwise(Value);
    }
}
