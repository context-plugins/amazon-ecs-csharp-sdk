using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteService>))]
public sealed class XAmzTargetDeleteService : OpenStringEnum<XAmzTargetDeleteService>
{
    private XAmzTargetDeleteService(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteService AmazonEc2ContainerServiceV20141113DeleteService = new(
        "AmazonEC2ContainerServiceV20141113.DeleteService");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteService => onAmazonEc2ContainerServiceV20141113DeleteService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteService, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteService) onAmazonEc2ContainerServiceV20141113DeleteService();
        else otherwise(Value);
    }
}
