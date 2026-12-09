using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

public record BucketsObjectTypesResponse
{
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
