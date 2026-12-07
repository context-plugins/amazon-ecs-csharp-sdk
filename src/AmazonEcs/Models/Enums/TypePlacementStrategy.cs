using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of placement strategy. The random placement strategy randomly places tasks on available candidates. The spread placement strategy spreads placement across available candidates evenly based on the field parameter. The binpack strategy places tasks on available candidates that have the least available amount of the resource that's specified with the field parameter. For example, if you binpack on memory, a task is placed on the instance with the least amount of remaining memory but still enough to run the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePlacementStrategy>))]
public sealed class TypePlacementStrategy : OpenStringEnum<TypePlacementStrategy>
{
    private TypePlacementStrategy(string value) : base(value)
    {
    }

    public static readonly TypePlacementStrategy Random = new("random");

    public static readonly TypePlacementStrategy Spread = new("spread");

    public static readonly TypePlacementStrategy Binpack = new("binpack");

    public TResult Match<TResult>(Func<TResult> onRandom,
        Func<TResult> onSpread,
        Func<TResult> onBinpack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Random => onRandom(),
            _ when this == Spread => onSpread(),
            _ when this == Binpack => onBinpack(),
            _ => otherwise(Value)
        };

    public void Match(Action onRandom, Action onSpread, Action onBinpack, Action<string> otherwise)
    {
        if (this == Random) onRandom();
        else if (this == Spread) onSpread();
        else if (this == Binpack) onBinpack();
        else otherwise(Value);
    }
}
