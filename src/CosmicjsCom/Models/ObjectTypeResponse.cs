using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

public record ObjectTypeResponse
{
    [JsonPropertyName("object_type")]
    public required ObjectTypeObjectTypeResponse ObjectType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
