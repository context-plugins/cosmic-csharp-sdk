using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

/// <summary>
/// Returned by delete operations.
/// </summary>
public record MessageResponse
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
