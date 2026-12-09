using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class GetStatusError : ApiError
{
    private readonly Optional<Status500ErrorGetStatus> _status500ErrorGetStatusValue;

    private GetStatusError(Optional<Status500ErrorGetStatus> status500ErrorGetStatusValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _status500ErrorGetStatusValue = status500ErrorGetStatusValue;
    }

    private static GetStatusError AsStatus500ErrorGetStatus(Status500ErrorGetStatus value) =>
        new(Optional<Status500ErrorGetStatus>.Some(value), default);

    private static GetStatusError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetStatus500ErrorGetStatus([NotNullWhen(true)] out Status500ErrorGetStatus? value) =>
        _status500ErrorGetStatusValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Status500ErrorGetStatus, TResult> onStatus500ErrorGetStatus,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetStatus500ErrorGetStatus(out var status500ErrorGetStatusValue) => onStatus500ErrorGetStatus(
                status500ErrorGetStatusValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetStatusError)} holds no value.")
        };

    public void Match(Action<Status500ErrorGetStatus> onStatus500ErrorGetStatus, Action<RawError> otherwise)
    {
        if (TryGetStatus500ErrorGetStatus(out var status500ErrorGetStatusValue)) onStatus500ErrorGetStatus(
            status500ErrorGetStatusValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetStatusError)} holds no value.");
    }

    private static Task<GetStatusError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<Status500ErrorGetStatus>().As(AsStatus500ErrorGetStatus),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetStatusError> Response { get; } = new(Create);
}
