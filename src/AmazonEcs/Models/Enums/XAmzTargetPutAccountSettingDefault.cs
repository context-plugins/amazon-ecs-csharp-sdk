using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAccountSettingDefault>))]
public sealed class XAmzTargetPutAccountSettingDefault : OpenStringEnum<XAmzTargetPutAccountSettingDefault>
{
    private XAmzTargetPutAccountSettingDefault(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAccountSettingDefault AmazonEc2ContainerServiceV20141113PutAccountSettingDefault = new(
        "AmazonEC2ContainerServiceV20141113.PutAccountSettingDefault");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113PutAccountSettingDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113PutAccountSettingDefault => onAmazonEc2ContainerServiceV20141113PutAccountSettingDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113PutAccountSettingDefault, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113PutAccountSettingDefault) onAmazonEc2ContainerServiceV20141113PutAccountSettingDefault();
        else otherwise(Value);
    }
}
