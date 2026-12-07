using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateClusterSettings>))]
public sealed class XAmzTargetUpdateClusterSettings : OpenStringEnum<XAmzTargetUpdateClusterSettings>
{
    private XAmzTargetUpdateClusterSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateClusterSettings AmazonEc2ContainerServiceV20141113UpdateClusterSettings = new(
        "AmazonEC2ContainerServiceV20141113.UpdateClusterSettings");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113UpdateClusterSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113UpdateClusterSettings => onAmazonEc2ContainerServiceV20141113UpdateClusterSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113UpdateClusterSettings, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113UpdateClusterSettings) onAmazonEc2ContainerServiceV20141113UpdateClusterSettings();
        else otherwise(Value);
    }
}
