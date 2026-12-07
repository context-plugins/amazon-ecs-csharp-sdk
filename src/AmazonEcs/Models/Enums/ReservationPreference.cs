using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The preference on when capacity reservations should be used. Valid values are: RESERVATIONS_ONLY - Exclusively launch instances into capacity reservations that match the instance requirements configured for the capacity provider. If none exist, instances will fail to provision. RESERVATIONS_FIRST - Prefer to launch instances into a capacity reservation if any exist that match the instance requirements configured for the capacity provider. If none exist, fall back to launching instances On-Demand. RESERVATIONS_EXCLUDED - Avoid using capacity reservations and launch exclusively On-Demand.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReservationPreference>))]
public sealed class ReservationPreference : OpenStringEnum<ReservationPreference>
{
    private ReservationPreference(string value) : base(value)
    {
    }

    public static readonly ReservationPreference ReservationsOnly = new("RESERVATIONS_ONLY");

    public static readonly ReservationPreference ReservationsFirst = new("RESERVATIONS_FIRST");

    public static readonly ReservationPreference ReservationsExcluded = new("RESERVATIONS_EXCLUDED");

    public TResult Match<TResult>(Func<TResult> onReservationsOnly,
        Func<TResult> onReservationsFirst,
        Func<TResult> onReservationsExcluded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReservationsOnly => onReservationsOnly(),
            _ when this == ReservationsFirst => onReservationsFirst(),
            _ when this == ReservationsExcluded => onReservationsExcluded(),
            _ => otherwise(Value)
        };

    public void Match(Action onReservationsOnly,
        Action onReservationsFirst,
        Action onReservationsExcluded,
        Action<string> otherwise)
    {
        if (this == ReservationsOnly) onReservationsOnly();
        else if (this == ReservationsFirst) onReservationsFirst();
        else if (this == ReservationsExcluded) onReservationsExcluded();
        else otherwise(Value);
    }
}
