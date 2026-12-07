using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeServiceRevisions>))]
public sealed class XAmzTargetDescribeServiceRevisions : OpenStringEnum<XAmzTargetDescribeServiceRevisions>
{
    private XAmzTargetDescribeServiceRevisions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeServiceRevisions AmazonEc2ContainerServiceV20141113DescribeServiceRevisions = new(
        "AmazonEC2ContainerServiceV20141113.DescribeServiceRevisions");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeServiceRevisions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeServiceRevisions => onAmazonEc2ContainerServiceV20141113DescribeServiceRevisions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeServiceRevisions, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeServiceRevisions) onAmazonEc2ContainerServiceV20141113DescribeServiceRevisions();
        else otherwise(Value);
    }
}
