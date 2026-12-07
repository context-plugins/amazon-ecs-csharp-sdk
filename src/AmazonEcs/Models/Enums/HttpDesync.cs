using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The desync mitigation mode for the load balancers that the gateway manages, which determines how the load balancers handle requests that might pose a security risk. The default is defensive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpDesync>))]
public sealed class HttpDesync : OpenStringEnum<HttpDesync>
{
    private HttpDesync(string value) : base(value)
    {
    }

    public static readonly HttpDesync Monitor = new("monitor");

    public static readonly HttpDesync Defensive = new("defensive");

    public static readonly HttpDesync Strictest = new("strictest");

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
