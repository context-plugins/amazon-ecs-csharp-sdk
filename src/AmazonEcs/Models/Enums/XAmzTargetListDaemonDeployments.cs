using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDaemonDeployments>))]
public sealed class XAmzTargetListDaemonDeployments : OpenStringEnum<XAmzTargetListDaemonDeployments>
{
    private XAmzTargetListDaemonDeployments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDaemonDeployments AmazonEc2ContainerServiceV20141113ListDaemonDeployments = new(
        "AmazonEC2ContainerServiceV20141113.ListDaemonDeployments");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListDaemonDeployments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListDaemonDeployments => onAmazonEc2ContainerServiceV20141113ListDaemonDeployments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListDaemonDeployments, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListDaemonDeployments) onAmazonEc2ContainerServiceV20141113ListDaemonDeployments();
        else otherwise(Value);
    }
}
