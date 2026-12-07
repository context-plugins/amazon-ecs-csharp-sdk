using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// CloudWatch provides two categories of monitoring: basic monitoring and detailed monitoring. By default, your managed instance is configured for basic monitoring. You can optionally enable detailed monitoring to help you more quickly identify and act on operational issues. You can enable or turn off detailed monitoring at launch or when the managed instance is running or stopped. For more information, see Detailed monitoring for Amazon ECS Managed Instances in the Amazon ECS Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Monitoring>))]
public sealed class Monitoring : OpenStringEnum<Monitoring>
{
    private Monitoring(string value) : base(value)
    {
    }

    public static readonly Monitoring Basic = new("BASIC");

    public static readonly Monitoring Detailed = new("DETAILED");

    public TResult Match<TResult>(Func<TResult> onBasic, Func<TResult> onDetailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Detailed => onDetailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onDetailed, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Detailed) onDetailed();
        else otherwise(Value);
    }
}
