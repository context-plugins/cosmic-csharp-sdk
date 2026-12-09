using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class GetObjectRevisionError : ApiError
{
    private readonly Optional<BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision> _bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue;

    private readonly Optional<BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision> _bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue;

    private readonly Optional<BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision> _bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue;

    private readonly Optional<BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision> _bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue;

    private readonly Optional<BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision> _bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue;

    private readonly Optional<BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision> _bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue;

    private GetObjectRevisionError(Optional<BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision> bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue,
        Optional<BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision> bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue,
        Optional<BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision> bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue,
        Optional<BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision> bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue,
        Optional<BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision> bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue,
        Optional<BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision> bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue =
            bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue;
        _bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue =
            bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue;
        _bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue =
            bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue;
        _bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue =
            bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue;
        _bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue =
            bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue;
        _bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue =
            bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue;
    }

    private static GetObjectRevisionError AsBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision(BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision value) =>
        new(
            Optional<BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static GetObjectRevisionError AsBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision(BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision value) =>
        new(
            default,
            Optional<BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static GetObjectRevisionError AsBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision(BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision value) =>
        new(
            default,
            default,
            Optional<BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision>.Some(value),
            default,
            default,
            default,
            default);

    private static GetObjectRevisionError AsBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision(BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision value) =>
        new(
            default,
            default,
            default,
            Optional<BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision>.Some(value),
            default,
            default,
            default);

    private static GetObjectRevisionError AsBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision(BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision>.Some(value),
            default,
            default);

    private static GetObjectRevisionError AsBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision(BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision>.Some(value),
            default);

    private static GetObjectRevisionError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision? value) =>
        _bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision? value) =>
        _bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision? value) =>
        _bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision? value) =>
        _bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision? value) =>
        _bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision? value) =>
        _bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision, TResult> onBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision,
        Func<BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision, TResult> onBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision,
        Func<BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision, TResult> onBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision,
        Func<BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision, TResult> onBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision,
        Func<BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision, TResult> onBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision,
        Func<BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision, TResult> onBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision(
                out var bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue) => onBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision(
                bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue),
            _ when TryGetBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision(
                out var bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue) => onBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision(
                bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue),
            _ when TryGetBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision(
                out var bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue) => onBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision(
                bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue),
            _ when TryGetBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision(
                out var bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue) => onBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision(
                bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue),
            _ when TryGetBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision(
                out var bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue) => onBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision(
                bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue),
            _ when TryGetBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision(
                out var bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue) => onBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision(
                bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetObjectRevisionError)} holds no value.")
        };

    public void Match(Action<BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision> onBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision,
        Action<BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision> onBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision,
        Action<BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision> onBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision,
        Action<BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision> onBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision,
        Action<BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision> onBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision,
        Action<BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision> onBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision,
        Action<RawError> otherwise)
    {
        if (TryGetBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision(
            out var bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue)) onBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision(
            bucketsObjectsRevisionsRevisionId400ErrorGetObjectRevisionValue);
        else if (TryGetBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision(
            out var bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue)) onBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision(
            bucketsObjectsRevisionsRevisionId401ErrorGetObjectRevisionValue);
        else if (TryGetBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision(
            out var bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue)) onBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision(
            bucketsObjectsRevisionsRevisionId402ErrorGetObjectRevisionValue);
        else if (TryGetBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision(
            out var bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue)) onBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision(
            bucketsObjectsRevisionsRevisionId404ErrorGetObjectRevisionValue);
        else if (TryGetBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision(
            out var bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue)) onBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision(
            bucketsObjectsRevisionsRevisionId429ErrorGetObjectRevisionValue);
        else if (TryGetBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision(
            out var bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue)) onBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision(
            bucketsObjectsRevisionsRevisionId500ErrorGetObjectRevisionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetObjectRevisionError)} holds no value.");
    }

    private static Task<GetObjectRevisionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision>().As(
                AsBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision),
            401 => response.Json<BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision>().As(
                AsBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision),
            402 => response.Json<BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision>().As(
                AsBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision),
            404 => response.Json<BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision>().As(
                AsBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision),
            429 => response.Json<BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision>().As(
                AsBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision),
            500 => response.Json<BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision>().As(
                AsBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetObjectRevisionError> Response { get; } = new(Create);
}
