using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutClusterCapacityProviders>))]
public sealed class XAmzTargetPutClusterCapacityProviders : OpenStringEnum<XAmzTargetPutClusterCapacityProviders>
{
    private XAmzTargetPutClusterCapacityProviders(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutClusterCapacityProviders AmazonEc2ContainerServiceV20141113PutClusterCapacityProviders = new(
        "AmazonEC2ContainerServiceV20141113.PutClusterCapacityProviders");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113PutClusterCapacityProviders,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113PutClusterCapacityProviders => onAmazonEc2ContainerServiceV20141113PutClusterCapacityProviders(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113PutClusterCapacityProviders, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113PutClusterCapacityProviders) onAmazonEc2ContainerServiceV20141113PutClusterCapacityProviders();
        else otherwise(Value);
    }
}
