using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record Resource
{
    /// <summary>
    /// The name of the resource, such as CPU, MEMORY, PORTS, PORTS_UDP, or a user-defined resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The type of the resource. Valid values: INTEGER, DOUBLE, LONG, or STRINGSET.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// When the doubleValue type is set, the value of the resource must be a double precision floating-point type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doubleValue")]
    public double? DoubleValue { get; init; }

    /// <summary>
    /// When the longValue type is set, the value of the resource must be an extended precision floating-point type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("longValue")]
    public int? LongValue { get; init; }

    /// <summary>
    /// When the integerValue type is set, the value of the resource must be an integer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integerValue")]
    public int? IntegerValue { get; init; }

    /// <summary>
    /// When the stringSetValue type is set, the value of the resource must be a string type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringSetValue")]
    public IReadOnlyList<string>? StringSetValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Resource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && DoubleValue.ValueEquals(other.DoubleValue)
            && LongValue.ValueEquals(other.LongValue)
            && IntegerValue.ValueEquals(other.IntegerValue)
            && StringSetValue.ValueEquals(other.StringSetValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(DoubleValue);
        hash.AddValue(LongValue);
        hash.AddValue(IntegerValue);
        hash.AddValue(StringSetValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
