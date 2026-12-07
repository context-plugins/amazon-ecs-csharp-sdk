using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccountSettings>))]
public sealed class XAmzTargetListAccountSettings : OpenStringEnum<XAmzTargetListAccountSettings>
{
    private XAmzTargetListAccountSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccountSettings AmazonEc2ContainerServiceV20141113ListAccountSettings = new(
        "AmazonEC2ContainerServiceV20141113.ListAccountSettings");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListAccountSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListAccountSettings => onAmazonEc2ContainerServiceV20141113ListAccountSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListAccountSettings, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListAccountSettings) onAmazonEc2ContainerServiceV20141113ListAccountSettings();
        else otherwise(Value);
    }
}
