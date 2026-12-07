using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListServiceDeployments>))]
public sealed class XAmzTargetListServiceDeployments : OpenStringEnum<XAmzTargetListServiceDeployments>
{
    private XAmzTargetListServiceDeployments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListServiceDeployments AmazonEc2ContainerServiceV20141113ListServiceDeployments = new(
        "AmazonEC2ContainerServiceV20141113.ListServiceDeployments");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListServiceDeployments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListServiceDeployments => onAmazonEc2ContainerServiceV20141113ListServiceDeployments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListServiceDeployments, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListServiceDeployments) onAmazonEc2ContainerServiceV20141113ListServiceDeployments();
        else otherwise(Value);
    }
}
