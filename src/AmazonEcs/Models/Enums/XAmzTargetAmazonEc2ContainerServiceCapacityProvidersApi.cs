using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi>
{
    private XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi AmazonEc2ContainerServiceV20141113DescribeCapacityProviders = new(
        "AmazonEC2ContainerServiceV20141113.DescribeCapacityProviders");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeCapacityProviders,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeCapacityProviders => onAmazonEc2ContainerServiceV20141113DescribeCapacityProviders(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeCapacityProviders, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeCapacityProviders) onAmazonEc2ContainerServiceV20141113DescribeCapacityProviders();
        else otherwise(Value);
    }
}
