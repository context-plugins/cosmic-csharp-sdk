using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Extensions;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

/// <summary>
/// One field in an Object type's content model.
/// </summary>
public record Metafield
{
    /// <summary>
    /// Assigned by Cosmic. Omit when creating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Label shown to editors in the dashboard.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key used in an Object's <c>metadata</c>.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Metafield type. See the Metafields documentation for the full list and the value shape each one expects.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Default value for the Metafield.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public JsonElement? Value { get; init; }

    /// <summary>
    /// Guidance shown to editors beneath the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("helptext")]
    public string? Helptext { get; init; }

    /// <summary>
    /// Whether Objects in this type must supply a value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("required")]
    public bool? Required { get; init; }

    /// <summary>
    /// Restricts uploads for File Metafields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media_validation_type")]
    public string? MediaValidationType { get; init; }

    /// <summary>
    /// Child Metafields, for <c>repeater</c> types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repeater_fields")]
    public IReadOnlyList<Metafield>? RepeaterFields { get; init; }

    /// <summary>
    /// Choices for select, radio, and checkbox types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Options
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Metafield? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Title.ValueEquals(other.Title)
            && Key.ValueEquals(other.Key)
            && Type.ValueEquals(other.Type)
            && Value.ValueEquals(other.Value)
            && Helptext.ValueEquals(other.Helptext)
            && Required.ValueEquals(other.Required)
            && MediaValidationType.ValueEquals(other.MediaValidationType)
            && RepeaterFields.ValueEquals(other.RepeaterFields)
            && Options.ValueEquals(other.Options)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Title);
        hash.AddValue(Key);
        hash.AddValue(Type);
        hash.AddValue(Value);
        hash.AddValue(Helptext);
        hash.AddValue(Required);
        hash.AddValue(MediaValidationType);
        hash.AddValue(RepeaterFields);
        hash.AddValue(Options);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
