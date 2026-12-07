using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateService>))]
public sealed class XAmzTargetUpdateService : OpenStringEnum<XAmzTargetUpdateService>
{
    private XAmzTargetUpdateService(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateService AmazonEc2ContainerServiceV20141113UpdateService = new(
        "AmazonEC2ContainerServiceV20141113.UpdateService");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateService => onAmazonEc2ContainerServiceV20141113UpdateService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateService, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateService) onAmazonEc2ContainerServiceV20141113UpdateService();
        else otherwise(Value);
    }
}
