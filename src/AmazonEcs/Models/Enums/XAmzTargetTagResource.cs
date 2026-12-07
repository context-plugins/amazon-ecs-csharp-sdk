using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AmazonEc2ContainerServiceV20141113TagResource = new(
        "AmazonEC2ContainerServiceV20141113.TagResource");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113TagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113TagResource => onAmazonEc2ContainerServiceV20141113TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113TagResource, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113TagResource) onAmazonEc2ContainerServiceV20141113TagResource();
        else otherwise(Value);
    }
}
