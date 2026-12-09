using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Extensions;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

/// <summary>
/// An OpenAPI 3.1 document.
/// </summary>
public record OpenapiJsonResponse
{
    [JsonPropertyName("openapi")]
    public required string Openapi
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("info")]
    public required IReadOnlyDictionary<string, JsonElement> Info
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("paths")]
    public required IReadOnlyDictionary<string, JsonElement> Paths
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpenapiJsonResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Openapi.ValueEquals(other.Openapi)
            && Info.ValueEquals(other.Info)
            && Paths.ValueEquals(other.Paths)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Openapi);
        hash.AddValue(Info);
        hash.AddValue(Paths);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
