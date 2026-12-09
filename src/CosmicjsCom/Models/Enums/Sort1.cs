using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Enum;

namespace CosmicjsCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sort1>))]
public sealed class Sort1 : OpenStringEnum<Sort1>
{
    private Sort1(string value) : base(value)
    {
    }

    public static readonly Sort1 CreatedAt = new("created_at");

    public static readonly Sort1 CreatedAt2 = new("-created_at");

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
