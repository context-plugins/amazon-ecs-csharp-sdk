using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of constraint. Use distinctInstance to ensure that each task in a particular group is running on a different container instance. Use memberOf to restrict the selection to a group of valid candidates.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePlacementConstraint>))]
public sealed class TypePlacementConstraint : OpenStringEnum<TypePlacementConstraint>
{
    private TypePlacementConstraint(string value) : base(value)
    {
    }

    public static readonly TypePlacementConstraint DistinctInstance = new("distinctInstance");

    public static readonly TypePlacementConstraint MemberOf = new("memberOf");

    public TResult Match<TResult>(Func<TResult> onDistinctInstance,
        Func<TResult> onMemberOf,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DistinctInstance => onDistinctInstance(),
            _ when this == MemberOf => onMemberOf(),
            _ => otherwise(Value)
        };

    public void Match(Action onDistinctInstance, Action onMemberOf, Action<string> otherwise)
    {
        if (this == DistinctInstance) onDistinctInstance();
        else if (this == MemberOf) onMemberOf();
        else otherwise(Value);
    }
}
