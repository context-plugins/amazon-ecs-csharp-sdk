using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource AmazonEc2ContainerServiceV20141113ListTagsForResource = new(
        "AmazonEC2ContainerServiceV20141113.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListTagsForResource => onAmazonEc2ContainerServiceV20141113ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListTagsForResource, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListTagsForResource) onAmazonEc2ContainerServiceV20141113ListTagsForResource();
        else otherwise(Value);
    }
}
