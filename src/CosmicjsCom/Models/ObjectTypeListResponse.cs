using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Extensions;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

public record ObjectTypeListResponse
{
    [JsonPropertyName("object_types")]
    public required IReadOnlyList<ObjectType> ObjectTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ObjectTypeListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ObjectTypes.ValueEquals(other.ObjectTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ObjectTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
