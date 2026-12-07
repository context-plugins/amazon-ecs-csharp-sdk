using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of constraint. The MemberOf constraint restricts selection to be from a group of valid candidates.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeTaskDefinitionPlacementConstraint>))]
public sealed class TypeTaskDefinitionPlacementConstraint : OpenStringEnum<TypeTaskDefinitionPlacementConstraint>
{
    private TypeTaskDefinitionPlacementConstraint(string value) : base(value)
    {
    }

    public static readonly TypeTaskDefinitionPlacementConstraint MemberOf = new("memberOf");

    public TResult Match<TResult>(Func<TResult> onMemberOf, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MemberOf => onMemberOf(),
            _ => otherwise(Value)
        };

    public void Match(Action onMemberOf, Action<string> otherwise)
    {
        if (this == MemberOf) onMemberOf();
        else otherwise(Value);
    }
}
