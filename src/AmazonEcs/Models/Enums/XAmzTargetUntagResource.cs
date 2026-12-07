using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AmazonEc2ContainerServiceV20141113UntagResource = new(
        "AmazonEC2ContainerServiceV20141113.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UntagResource => onAmazonEc2ContainerServiceV20141113UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UntagResource, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UntagResource) onAmazonEc2ContainerServiceV20141113UntagResource();
        else otherwise(Value);
    }
}
