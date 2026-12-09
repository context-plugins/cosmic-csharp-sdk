using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Extensions;
using CosmicjsCom.Core.Models;

namespace CosmicjsCom.Models;

/// <summary>
/// The content model shared by every Object in the type.
/// </summary>
public record ObjectType
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Singular label, used in dashboard copy such as "New Bike".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("singular")]
    public string? Singular { get; init; }

    /// <summary>
    /// Unique within the Bucket. This is the value you pass as <c>type</c> when querying Objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    /// <summary>
    /// Whether the type holds exactly one Object, as for a home page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("singleton")]
    public bool? Singleton { get; init; }

    /// <summary>
    /// Unicode emoji shown beside the type in the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emoji")]
    public string? Emoji { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metafields")]
    public IReadOnlyList<Metafield>? Metafields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public Options? Options { get; init; }

    /// <summary>
    /// Whether Objects in this type can exist in multiple locales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localization")]
    public bool? Localization { get; init; }

    /// <summary>
    /// Locale codes available in this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locales")]
    public IReadOnlyList<string>? Locales { get; init; }

    /// <summary>
    /// Default locale for new Objects in this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority_locale")]
    public string? PriorityLocale { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modified_at")]
    public DateTimeOffset? ModifiedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ObjectType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Title.ValueEquals(other.Title)
            && Singular.ValueEquals(other.Singular)
            && Slug.ValueEquals(other.Slug)
            && Singleton.ValueEquals(other.Singleton)
            && Emoji.ValueEquals(other.Emoji)
            && Metafields.ValueEquals(other.Metafields)
            && Options.ValueEquals(other.Options)
            && Localization.ValueEquals(other.Localization)
            && Locales.ValueEquals(other.Locales)
            && PriorityLocale.ValueEquals(other.PriorityLocale)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Title);
        hash.AddValue(Singular);
        hash.AddValue(Slug);
        hash.AddValue(Singleton);
        hash.AddValue(Emoji);
        hash.AddValue(Metafields);
        hash.AddValue(Options);
        hash.AddValue(Localization);
        hash.AddValue(Locales);
        hash.AddValue(PriorityLocale);
        hash.AddValue(CreatedAt);
        hash.AddValue(ModifiedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
