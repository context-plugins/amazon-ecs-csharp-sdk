using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi>
{
    private XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi AmazonEc2ContainerServiceV20141113DescribeServiceDeployments = new(
        "AmazonEC2ContainerServiceV20141113.DescribeServiceDeployments");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DescribeServiceDeployments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DescribeServiceDeployments => onAmazonEc2ContainerServiceV20141113DescribeServiceDeployments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DescribeServiceDeployments, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DescribeServiceDeployments) onAmazonEc2ContainerServiceV20141113DescribeServiceDeployments();
        else otherwise(Value);
    }
}
