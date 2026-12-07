using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The IP address type for the load balancers that the gateway manages. The default is dualstack.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressType>))]
public sealed class IpAddressType : OpenStringEnum<IpAddressType>
{
    private IpAddressType(string value) : base(value)
    {
    }

    public static readonly IpAddressType Ipv4 = new("ipv4");

    public static readonly IpAddressType Dualstack = new("dualstack");

    public static readonly IpAddressType DualstackWithoutPublicIpv4 = new("dualstack-without-public-ipv4");

    public TResult Match<TResult>(Func<TResult> onIpv4,
        Func<TResult> onDualstack,
        Func<TResult> onDualstackWithoutPublicIpv4,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Dualstack => onDualstack(),
            _ when this == DualstackWithoutPublicIpv4 => onDualstackWithoutPublicIpv4(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onDualstack, Action onDualstackWithoutPublicIpv4, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Dualstack) onDualstack();
        else if (this == DualstackWithoutPublicIpv4) onDualstackWithoutPublicIpv4();
        else otherwise(Value);
    }
}
