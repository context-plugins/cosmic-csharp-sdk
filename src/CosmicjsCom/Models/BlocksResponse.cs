using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Extensions;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

public record BlocksResponse
{
    /// <summary>
    /// The Bucket's content Blocks. Empty when none are configured.
    /// </summary>
    [JsonPropertyName("blocks")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Blocks
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BlocksResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Blocks.ValueEquals(other.Blocks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Blocks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
