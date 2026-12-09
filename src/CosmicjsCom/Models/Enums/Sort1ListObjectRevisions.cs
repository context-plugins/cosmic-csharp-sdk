using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Enum;

namespace CosmicjsCom.Models.Enums;

/// <summary>
/// Sort order. Prefix with <c>-</c> for descending.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sort1ListObjectRevisions>))]
public sealed class Sort1ListObjectRevisions : OpenStringEnum<Sort1ListObjectRevisions>
{
    private Sort1ListObjectRevisions(string value) : base(value)
    {
    }

    public static readonly Sort1ListObjectRevisions CreatedAt = new("created_at");

    public static readonly Sort1ListObjectRevisions CreatedAt2 = new("-created_at");

    public TResult Match<TResult>(Func<TResult> onCreatedAt,
        Func<TResult> onCreatedAt2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatedAt => onCreatedAt(),
            _ when this == CreatedAt2 => onCreatedAt2(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatedAt, Action onCreatedAt2, Action<string> otherwise)
    {
        if (this == CreatedAt) onCreatedAt();
        else if (this == CreatedAt2) onCreatedAt2();
        else otherwise(Value);
    }
}
