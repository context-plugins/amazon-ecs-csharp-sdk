using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The name of the cluster setting. The value is containerInsights.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAmazonEc2ContainerServiceClustersApi>))]
public sealed class NameAmazonEc2ContainerServiceClustersApi : OpenStringEnum<NameAmazonEc2ContainerServiceClustersApi>
{
    private NameAmazonEc2ContainerServiceClustersApi(string value) : base(value)
    {
    }

    public static readonly NameAmazonEc2ContainerServiceClustersApi ContainerInsights = new("containerInsights");

    public TResult Match<TResult>(Func<TResult> onContainerInsights, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContainerInsights => onContainerInsights(),
            _ => otherwise(Value)
        };

    public void Match(Action onContainerInsights, Action<string> otherwise)
    {
        if (this == ContainerInsights) onContainerInsights();
        else otherwise(Value);
    }
}
