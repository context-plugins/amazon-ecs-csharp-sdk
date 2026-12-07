using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The desync mitigation mode for the load balancers that the gateway manages.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpDesyncVariantPkkmuh>))]
public sealed class HttpDesyncVariantPkkmuh : OpenStringEnum<HttpDesyncVariantPkkmuh>
{
    private HttpDesyncVariantPkkmuh(string value) : base(value)
    {
    }

    public static readonly HttpDesyncVariantPkkmuh Monitor = new("monitor");

    public static readonly HttpDesyncVariantPkkmuh Defensive = new("defensive");

    public static readonly HttpDesyncVariantPkkmuh Strictest = new("strictest");

    public TResult Match<TResult>(Func<TResult> onMonitor,
        Func<TResult> onDefensive,
        Func<TResult> onStrictest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Monitor => onMonitor(),
            _ when this == Defensive => onDefensive(),
            _ when this == Strictest => onStrictest(),
            _ => otherwise(Value)
        };

    public void Match(Action onMonitor, Action onDefensive, Action onStrictest, Action<string> otherwise)
    {
        if (this == Monitor) onMonitor();
        else if (this == Defensive) onDefensive();
        else if (this == Strictest) onStrictest();
        else otherwise(Value);
    }
}
