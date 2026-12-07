using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The protocol that's used for the port mapping. Valid values are tcp and udp (case-sensitive). The default is tcp. Amazon ECS treats any other specified value as tcp. protocol is immutable in a Service Connect service. To update this field, you must delete and redeploy the service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAmazonEc2ContainerServiceTaskDefinitionsApi>))]
public sealed class ProtocolAmazonEc2ContainerServiceTaskDefinitionsApi : OpenStringEnum<ProtocolAmazonEc2ContainerServiceTaskDefinitionsApi>
{
    private ProtocolAmazonEc2ContainerServiceTaskDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAmazonEc2ContainerServiceTaskDefinitionsApi Tcp = new("tcp");

    public static readonly ProtocolAmazonEc2ContainerServiceTaskDefinitionsApi Udp = new("udp");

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
