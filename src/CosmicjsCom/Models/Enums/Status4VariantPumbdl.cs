using System;
using System.Text.Json.Serialization;
using CosmicjsCom.Core.Enum;

namespace CosmicjsCom.Models.Enums;

/// <summary>
/// Which version of each Object to return. <c>any</c> returns the latest draft or published version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status4VariantPumbdl>))]
public sealed class Status4VariantPumbdl : OpenStringEnum<Status4VariantPumbdl>
{
    private Status4VariantPumbdl(string value) : base(value)
    {
    }

    public static readonly Status4VariantPumbdl Published = new("published");

    public static readonly Status4VariantPumbdl Draft = new("draft");

    public static readonly Status4VariantPumbdl Any = new("any");

    public TResult Match<TResult>(Func<TResult> onPublished,
        Func<TResult> onDraft,
        Func<TResult> onAny,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Published => onPublished(),
            _ when this == Draft => onDraft(),
            _ when this == Any => onAny(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublished, Action onDraft, Action onAny, Action<string> otherwise)
    {
        if (this == Published) onPublished();
        else if (this == Draft) onDraft();
        else if (this == Any) onAny();
        else otherwise(Value);
    }
}
