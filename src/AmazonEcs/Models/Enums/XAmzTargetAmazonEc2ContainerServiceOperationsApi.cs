using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceOperationsApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceOperationsApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceOperationsApi>
{
    private XAmzTargetAmazonEc2ContainerServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceOperationsApi AmazonEc2ContainerServiceV20141113ContinueServiceDeployment = new(
        "AmazonEC2ContainerServiceV20141113.ContinueServiceDeployment");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ContinueServiceDeployment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ContinueServiceDeployment => onAmazonEc2ContainerServiceV20141113ContinueServiceDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ContinueServiceDeployment, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ContinueServiceDeployment) onAmazonEc2ContainerServiceV20141113ContinueServiceDeployment();
        else otherwise(Value);
    }
}
