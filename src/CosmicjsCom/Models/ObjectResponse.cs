using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

public record ObjectResponse
{
    [JsonPropertyName("object")]
    public required ObjectVariantUsqyhx Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
