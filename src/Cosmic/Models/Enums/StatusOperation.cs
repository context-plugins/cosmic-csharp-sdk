using System;
using System.Text.Json.Serialization;
using Cosmic.Core.Enum;

namespace Cosmic.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusOperation>))]
public sealed class StatusOperation : OpenStringEnum<StatusOperation>
{
    private StatusOperation(string value) : base(value)
    {
    }

    public static readonly StatusOperation Success = new("success");

    public static readonly StatusOperation Error = new("error");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onError, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
