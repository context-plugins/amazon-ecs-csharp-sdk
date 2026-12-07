using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The capacity option type. This determines whether Amazon ECS launches On-Demand, Spot or Capacity Reservation Instances for your managed instance capacity provider. Valid values are: ON_DEMAND - Launches standard On-Demand Instances. On-Demand Instances provide predictable pricing and availability. SPOT - Launches Spot Instances that use spare Amazon EC2 capacity at reduced cost. Spot Instances can be interrupted by Amazon EC2 with a two-minute notification when the capacity is needed back. RESERVED - Launches Instances using Amazon EC2 Capacity Reservations. Capacity Reservations allow you to
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityOptionType>))]
public sealed class CapacityOptionType : OpenStringEnum<CapacityOptionType>
{
    private CapacityOptionType(string value) : base(value)
    {
    }

    public static readonly CapacityOptionType OnDemand = new("ON_DEMAND");

    public static readonly CapacityOptionType Spot = new("SPOT");

    public static readonly CapacityOptionType Reserved = new("RESERVED");

    public TResult Match<TResult>(Func<TResult> onOnDemand,
        Func<TResult> onSpot,
        Func<TResult> onReserved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Spot => onSpot(),
            _ when this == Reserved => onReserved(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onSpot, Action onReserved, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Spot) onSpot();
        else if (this == Reserved) onReserved();
        else otherwise(Value);
    }
}
