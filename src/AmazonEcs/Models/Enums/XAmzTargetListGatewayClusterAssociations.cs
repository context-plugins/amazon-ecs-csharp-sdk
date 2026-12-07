using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGatewayClusterAssociations>))]
public sealed class XAmzTargetListGatewayClusterAssociations : OpenStringEnum<XAmzTargetListGatewayClusterAssociations>
{
    private XAmzTargetListGatewayClusterAssociations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGatewayClusterAssociations AmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations = new(
        "AmazonEC2ContainerServiceV20141113.ListGatewayClusterAssociations");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations => onAmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations,
        Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations) onAmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations();
        else otherwise(Value);
    }
}
