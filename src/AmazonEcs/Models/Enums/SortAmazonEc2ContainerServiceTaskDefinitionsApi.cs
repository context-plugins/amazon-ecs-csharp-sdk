using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The order to sort the results in. Valid values are ASC and DESC. By default, (ASC) task definitions are listed lexicographically by family name and in ascending numerical order by revision so that the newest task definitions in a family are listed last. Setting this parameter to DESC reverses the sort order on family name and revision. This is so that the newest task definitions in a family are listed first.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortAmazonEc2ContainerServiceTaskDefinitionsApi>))]
public sealed class SortAmazonEc2ContainerServiceTaskDefinitionsApi : OpenStringEnum<SortAmazonEc2ContainerServiceTaskDefinitionsApi>
{
    private SortAmazonEc2ContainerServiceTaskDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly SortAmazonEc2ContainerServiceTaskDefinitionsApi Asc = new("ASC");

    public static readonly SortAmazonEc2ContainerServiceTaskDefinitionsApi Desc = new("DESC");

    public TResult Match<TResult>(Func<TResult> onAsc, Func<TResult> onDesc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
