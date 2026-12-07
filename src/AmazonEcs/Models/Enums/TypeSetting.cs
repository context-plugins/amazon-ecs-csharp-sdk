using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Indicates whether Amazon Web Services manages the account setting, or if the user manages it. aws_managed account settings are read-only, as Amazon Web Services manages such on the customer's behalf. Currently, the guardDutyActivate account setting is the only one Amazon Web Services manages.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSetting>))]
public sealed class TypeSetting : OpenStringEnum<TypeSetting>
{
    private TypeSetting(string value) : base(value)
    {
    }

    public static readonly TypeSetting User = new("user");

    public static readonly TypeSetting AwsManaged = new("aws_managed");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onAwsManaged, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == AwsManaged => onAwsManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onAwsManaged, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == AwsManaged) onAwsManaged();
        else otherwise(Value);
    }
}
