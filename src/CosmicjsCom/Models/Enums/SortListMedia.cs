using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Enum;

namespace CosmicjsCom.Models.Enums;

/// <summary>
/// Sort order. Prefix with <c>-</c> for descending.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortListMedia>))]
public sealed class SortListMedia : OpenStringEnum<SortListMedia>
{
    private SortListMedia(string value) : base(value)
    {
    }

    public static readonly SortListMedia CreatedAt = new("created_at");

    public static readonly SortListMedia CreatedAt2 = new("-created_at");

    public static readonly SortListMedia ModifiedAt = new("modified_at");

    public static readonly SortListMedia ModifiedAt2 = new("-modified_at");

    public static readonly SortListMedia Random = new("random");

    public TResult Match<TResult>(Func<TResult> onCreatedAt,
        Func<TResult> onCreatedAt2,
        Func<TResult> onModifiedAt,
        Func<TResult> onModifiedAt2,
        Func<TResult> onRandom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatedAt => onCreatedAt(),
            _ when this == CreatedAt2 => onCreatedAt2(),
            _ when this == ModifiedAt => onModifiedAt(),
            _ when this == ModifiedAt2 => onModifiedAt2(),
            _ when this == Random => onRandom(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatedAt,
        Action onCreatedAt2,
        Action onModifiedAt,
        Action onModifiedAt2,
        Action onRandom,
        Action<string> otherwise)
    {
        if (this == CreatedAt) onCreatedAt();
        else if (this == CreatedAt2) onCreatedAt2();
        else if (this == ModifiedAt) onModifiedAt();
        else if (this == ModifiedAt2) onModifiedAt2();
        else if (this == Random) onRandom();
        else otherwise(Value);
    }
}
