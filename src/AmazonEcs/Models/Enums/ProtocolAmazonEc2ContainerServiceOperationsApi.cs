using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The protocol used for the network binding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAmazonEc2ContainerServiceOperationsApi>))]
public sealed class ProtocolAmazonEc2ContainerServiceOperationsApi : OpenStringEnum<ProtocolAmazonEc2ContainerServiceOperationsApi>
{
    private ProtocolAmazonEc2ContainerServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAmazonEc2ContainerServiceOperationsApi Tcp = new("tcp");

    public static readonly ProtocolAmazonEc2ContainerServiceOperationsApi Udp = new("udp");

    public TResult Match<TResult>(Func<TResult> onTcp, Func<TResult> onUdp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tcp => onTcp(),
            _ when this == Udp => onUdp(),
            _ => otherwise(Value)
        };

    public void Match(Action onTcp, Action onUdp, Action<string> otherwise)
    {
        if (this == Tcp) onTcp();
        else if (this == Udp) onUdp();
        else otherwise(Value);
    }
}
