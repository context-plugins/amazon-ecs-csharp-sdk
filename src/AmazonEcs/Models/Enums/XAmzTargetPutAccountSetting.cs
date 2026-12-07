using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAccountSetting>))]
public sealed class XAmzTargetPutAccountSetting : OpenStringEnum<XAmzTargetPutAccountSetting>
{
    private XAmzTargetPutAccountSetting(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAccountSetting AmazonEc2ContainerServiceV20141113PutAccountSetting = new(
        "AmazonEC2ContainerServiceV20141113.PutAccountSetting");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113PutAccountSetting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113PutAccountSetting => onAmazonEc2ContainerServiceV20141113PutAccountSetting(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113PutAccountSetting, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113PutAccountSetting) onAmazonEc2ContainerServiceV20141113PutAccountSetting();
        else otherwise(Value);
    }
}
