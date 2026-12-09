using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Extensions;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Core.Validation;
using CosmicjsCom.Core.Validation.Attributes;

namespace CosmicjsCom.Models;

public record BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision
{
    /// <summary>
    /// The HTTP status code, repeated in the body.
    /// </summary>
    [JsonPropertyName("status")]
    public required int Status { get; init; }

    /// <summary>
    /// A human-readable explanation that tries to name the specific problem.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Where to look for the correct usage. Present on the <c>Route not found</c> response returned for unrecognized paths.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentation")]
    [Format(FormatKind.Uri)]
    public string? Documentation { get; init; }

    /// <summary>
    /// Recovery suggestions, such as the host that actually serves the requested path. Present on the <c>Route not found</c> response returned for unrecognized paths.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hints")]
    public IReadOnlyList<string>? Hints { get; init; }

    /// <summary>
    /// Per-field validation failures, when the error came from schema validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Details
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Message.ValueEquals(other.Message)
            && Documentation.ValueEquals(other.Documentation)
            && Hints.ValueEquals(other.Hints)
            && Details.ValueEquals(other.Details)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Message);
        hash.AddValue(Documentation);
        hash.AddValue(Hints);
        hash.AddValue(Details);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
