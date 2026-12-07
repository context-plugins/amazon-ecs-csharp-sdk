using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncludeAmazonEc2ContainerServiceClustersApi>))]
public sealed class IncludeAmazonEc2ContainerServiceClustersApi : OpenStringEnum<IncludeAmazonEc2ContainerServiceClustersApi>
{
    private IncludeAmazonEc2ContainerServiceClustersApi(string value) : base(value)
    {
    }

    public static readonly IncludeAmazonEc2ContainerServiceClustersApi Attachments = new("ATTACHMENTS");

    public static readonly IncludeAmazonEc2ContainerServiceClustersApi Configurations = new("CONFIGURATIONS");

    public static readonly IncludeAmazonEc2ContainerServiceClustersApi Settings = new("SETTINGS");

    public static readonly IncludeAmazonEc2ContainerServiceClustersApi Statistics = new("STATISTICS");

    public static readonly IncludeAmazonEc2ContainerServiceClustersApi Tags = new("TAGS");

    public TResult Match<TResult>(Func<TResult> onAttachments,
        Func<TResult> onConfigurations,
        Func<TResult> onSettings,
        Func<TResult> onStatistics,
        Func<TResult> onTags,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Attachments => onAttachments(),
            _ when this == Configurations => onConfigurations(),
            _ when this == Settings => onSettings(),
            _ when this == Statistics => onStatistics(),
            _ when this == Tags => onTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onAttachments,
        Action onConfigurations,
        Action onSettings,
        Action onStatistics,
        Action onTags,
        Action<string> otherwise)
    {
        if (this == Attachments) onAttachments();
        else if (this == Configurations) onConfigurations();
        else if (this == Settings) onSettings();
        else if (this == Statistics) onStatistics();
        else if (this == Tags) onTags();
        else otherwise(Value);
    }
}
