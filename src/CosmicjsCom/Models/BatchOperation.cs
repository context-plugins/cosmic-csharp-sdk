using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Extensions;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models.Enums;

namespace CosmicjsCom.Models;

/// <summary>
/// One operation in a batch request.
/// </summary>
public record BatchOperation
{
    [JsonPropertyName("method")]
    public required Method Method
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Required for <c>edit</c> and <c>delete</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("object_id")]
    public string? ObjectId { get; init; }

    /// <summary>
    /// Required for <c>add</c> and <c>edit</c>. Accepts the same properties as the single-Object create and update endpoints.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("object")]
    public IReadOnlyDictionary<string, JsonElement>? Object
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger_webhook")]
    public bool? TriggerWebhook { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchOperation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Method.ValueEquals(other.Method)
            && ObjectId.ValueEquals(other.ObjectId)
            && Object.ValueEquals(other.Object)
            && TriggerWebhook.ValueEquals(other.TriggerWebhook)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Method);
        hash.AddValue(ObjectId);
        hash.AddValue(Object);
        hash.AddValue(TriggerWebhook);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
