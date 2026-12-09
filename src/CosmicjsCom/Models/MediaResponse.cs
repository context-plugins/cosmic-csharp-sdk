using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

public record MediaResponse
{
    [JsonPropertyName("media")]
    public required MediaMediaResponse Media
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
