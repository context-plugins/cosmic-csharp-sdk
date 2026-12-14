using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Cosmic.Core.Extensions;

namespace Cosmic.Models;

public record BatchRequest
{
    [JsonPropertyName("operations")]
    [MinLength(1)]
    [MaxLength(25)]
    public required IReadOnlyList<BatchOperation> Operations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(BatchRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Operations.ValueEquals(other.Operations);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Operations);

        return hash.ToHashCode();
    }
}
