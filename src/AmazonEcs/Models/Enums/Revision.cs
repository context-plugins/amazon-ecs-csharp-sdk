using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The revision filter to apply. Specify LAST_REGISTERED to return only the last registered revision for each daemon task definition family.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Revision>))]
public sealed class Revision : OpenStringEnum<Revision>
{
    private Revision(string value) : base(value)
    {
    }

    public static readonly Revision LastRegistered = new("LAST_REGISTERED");

    public TResult Match<TResult>(Func<TResult> onLastRegistered, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LastRegistered => onLastRegistered(),
            _ => otherwise(Value)
        };

    public void Match(Action onLastRegistered, Action<string> otherwise)
    {
        if (this == LastRegistered) onLastRegistered();
        else otherwise(Value);
    }
}
