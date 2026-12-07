using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi>
{
    private XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi AmazonEc2ContainerServiceV20141113CreateService = new(
        "AmazonEC2ContainerServiceV20141113.CreateService");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113CreateService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113CreateService => onAmazonEc2ContainerServiceV20141113CreateService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113CreateService, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113CreateService) onAmazonEc2ContainerServiceV20141113CreateService();
        else otherwise(Value);
    }
}
