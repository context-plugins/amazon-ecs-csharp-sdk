using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AmazonEc2ContainerServiceV20141113DeleteAccountSetting = new(
        "AmazonEC2ContainerServiceV20141113.DeleteAccountSetting");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteAccountSetting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteAccountSetting => onAmazonEc2ContainerServiceV20141113DeleteAccountSetting(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteAccountSetting, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteAccountSetting) onAmazonEc2ContainerServiceV20141113DeleteAccountSetting();
        else otherwise(Value);
    }
}
