using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class BatchObjectsError : ApiError
{
    private readonly Optional<BucketsObjectsBatch400ErrorBatchObjects> _bucketsObjectsBatch400ErrorBatchObjectsValue;

    private readonly Optional<BucketsObjectsBatch401ErrorBatchObjects> _bucketsObjectsBatch401ErrorBatchObjectsValue;

    private readonly Optional<BucketsObjectsBatch402ErrorBatchObjects> _bucketsObjectsBatch402ErrorBatchObjectsValue;

    private readonly Optional<BucketsObjectsBatch404ErrorBatchObjects> _bucketsObjectsBatch404ErrorBatchObjectsValue;

    private readonly Optional<BucketsObjectsBatch429ErrorBatchObjects> _bucketsObjectsBatch429ErrorBatchObjectsValue;

    private readonly Optional<BucketsObjectsBatch500ErrorBatchObjects> _bucketsObjectsBatch500ErrorBatchObjectsValue;

    private BatchObjectsError(Optional<BucketsObjectsBatch400ErrorBatchObjects> bucketsObjectsBatch400ErrorBatchObjectsValue,
        Optional<BucketsObjectsBatch401ErrorBatchObjects> bucketsObjectsBatch401ErrorBatchObjectsValue,
        Optional<BucketsObjectsBatch402ErrorBatchObjects> bucketsObjectsBatch402ErrorBatchObjectsValue,
        Optional<BucketsObjectsBatch404ErrorBatchObjects> bucketsObjectsBatch404ErrorBatchObjectsValue,
        Optional<BucketsObjectsBatch429ErrorBatchObjects> bucketsObjectsBatch429ErrorBatchObjectsValue,
        Optional<BucketsObjectsBatch500ErrorBatchObjects> bucketsObjectsBatch500ErrorBatchObjectsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bucketsObjectsBatch400ErrorBatchObjectsValue = bucketsObjectsBatch400ErrorBatchObjectsValue;
        _bucketsObjectsBatch401ErrorBatchObjectsValue = bucketsObjectsBatch401ErrorBatchObjectsValue;
        _bucketsObjectsBatch402ErrorBatchObjectsValue = bucketsObjectsBatch402ErrorBatchObjectsValue;
        _bucketsObjectsBatch404ErrorBatchObjectsValue = bucketsObjectsBatch404ErrorBatchObjectsValue;
        _bucketsObjectsBatch429ErrorBatchObjectsValue = bucketsObjectsBatch429ErrorBatchObjectsValue;
        _bucketsObjectsBatch500ErrorBatchObjectsValue = bucketsObjectsBatch500ErrorBatchObjectsValue;
    }

    private static BatchObjectsError AsBucketsObjectsBatch400ErrorBatchObjects(BucketsObjectsBatch400ErrorBatchObjects value) =>
        new(
            Optional<BucketsObjectsBatch400ErrorBatchObjects>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static BatchObjectsError AsBucketsObjectsBatch401ErrorBatchObjects(BucketsObjectsBatch401ErrorBatchObjects value) =>
        new(
            default,
            Optional<BucketsObjectsBatch401ErrorBatchObjects>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static BatchObjectsError AsBucketsObjectsBatch402ErrorBatchObjects(BucketsObjectsBatch402ErrorBatchObjects value) =>
        new(
            default,
            default,
            Optional<BucketsObjectsBatch402ErrorBatchObjects>.Some(value),
            default,
            default,
            default,
            default);

    private static BatchObjectsError AsBucketsObjectsBatch404ErrorBatchObjects(BucketsObjectsBatch404ErrorBatchObjects value) =>
        new(
            default,
            default,
            default,
            Optional<BucketsObjectsBatch404ErrorBatchObjects>.Some(value),
            default,
            default,
            default);

    private static BatchObjectsError AsBucketsObjectsBatch429ErrorBatchObjects(BucketsObjectsBatch429ErrorBatchObjects value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<BucketsObjectsBatch429ErrorBatchObjects>.Some(value),
            default,
            default);

    private static BatchObjectsError AsBucketsObjectsBatch500ErrorBatchObjects(BucketsObjectsBatch500ErrorBatchObjects value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<BucketsObjectsBatch500ErrorBatchObjects>.Some(value),
            default);

    private static BatchObjectsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBucketsObjectsBatch400ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch400ErrorBatchObjects? value) =>
        _bucketsObjectsBatch400ErrorBatchObjectsValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsBatch401ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch401ErrorBatchObjects? value) =>
        _bucketsObjectsBatch401ErrorBatchObjectsValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsBatch402ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch402ErrorBatchObjects? value) =>
        _bucketsObjectsBatch402ErrorBatchObjectsValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsBatch404ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch404ErrorBatchObjects? value) =>
        _bucketsObjectsBatch404ErrorBatchObjectsValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsBatch429ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch429ErrorBatchObjects? value) =>
        _bucketsObjectsBatch429ErrorBatchObjectsValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsBatch500ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch500ErrorBatchObjects? value) =>
        _bucketsObjectsBatch500ErrorBatchObjectsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BucketsObjectsBatch400ErrorBatchObjects, TResult> onBucketsObjectsBatch400ErrorBatchObjects,
        Func<BucketsObjectsBatch401ErrorBatchObjects, TResult> onBucketsObjectsBatch401ErrorBatchObjects,
        Func<BucketsObjectsBatch402ErrorBatchObjects, TResult> onBucketsObjectsBatch402ErrorBatchObjects,
        Func<BucketsObjectsBatch404ErrorBatchObjects, TResult> onBucketsObjectsBatch404ErrorBatchObjects,
        Func<BucketsObjectsBatch429ErrorBatchObjects, TResult> onBucketsObjectsBatch429ErrorBatchObjects,
        Func<BucketsObjectsBatch500ErrorBatchObjects, TResult> onBucketsObjectsBatch500ErrorBatchObjects,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBucketsObjectsBatch400ErrorBatchObjects(
                out var bucketsObjectsBatch400ErrorBatchObjectsValue) => onBucketsObjectsBatch400ErrorBatchObjects(
                bucketsObjectsBatch400ErrorBatchObjectsValue),
            _ when TryGetBucketsObjectsBatch401ErrorBatchObjects(
                out var bucketsObjectsBatch401ErrorBatchObjectsValue) => onBucketsObjectsBatch401ErrorBatchObjects(
                bucketsObjectsBatch401ErrorBatchObjectsValue),
            _ when TryGetBucketsObjectsBatch402ErrorBatchObjects(
                out var bucketsObjectsBatch402ErrorBatchObjectsValue) => onBucketsObjectsBatch402ErrorBatchObjects(
                bucketsObjectsBatch402ErrorBatchObjectsValue),
            _ when TryGetBucketsObjectsBatch404ErrorBatchObjects(
                out var bucketsObjectsBatch404ErrorBatchObjectsValue) => onBucketsObjectsBatch404ErrorBatchObjects(
                bucketsObjectsBatch404ErrorBatchObjectsValue),
            _ when TryGetBucketsObjectsBatch429ErrorBatchObjects(
                out var bucketsObjectsBatch429ErrorBatchObjectsValue) => onBucketsObjectsBatch429ErrorBatchObjects(
                bucketsObjectsBatch429ErrorBatchObjectsValue),
            _ when TryGetBucketsObjectsBatch500ErrorBatchObjects(
                out var bucketsObjectsBatch500ErrorBatchObjectsValue) => onBucketsObjectsBatch500ErrorBatchObjects(
                bucketsObjectsBatch500ErrorBatchObjectsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BatchObjectsError)} holds no value.")
        };

    public void Match(Action<BucketsObjectsBatch400ErrorBatchObjects> onBucketsObjectsBatch400ErrorBatchObjects,
        Action<BucketsObjectsBatch401ErrorBatchObjects> onBucketsObjectsBatch401ErrorBatchObjects,
        Action<BucketsObjectsBatch402ErrorBatchObjects> onBucketsObjectsBatch402ErrorBatchObjects,
        Action<BucketsObjectsBatch404ErrorBatchObjects> onBucketsObjectsBatch404ErrorBatchObjects,
        Action<BucketsObjectsBatch429ErrorBatchObjects> onBucketsObjectsBatch429ErrorBatchObjects,
        Action<BucketsObjectsBatch500ErrorBatchObjects> onBucketsObjectsBatch500ErrorBatchObjects,
        Action<RawError> otherwise)
    {
        if (TryGetBucketsObjectsBatch400ErrorBatchObjects(
            out var bucketsObjectsBatch400ErrorBatchObjectsValue)) onBucketsObjectsBatch400ErrorBatchObjects(
            bucketsObjectsBatch400ErrorBatchObjectsValue);
        else if (TryGetBucketsObjectsBatch401ErrorBatchObjects(
            out var bucketsObjectsBatch401ErrorBatchObjectsValue)) onBucketsObjectsBatch401ErrorBatchObjects(
            bucketsObjectsBatch401ErrorBatchObjectsValue);
        else if (TryGetBucketsObjectsBatch402ErrorBatchObjects(
            out var bucketsObjectsBatch402ErrorBatchObjectsValue)) onBucketsObjectsBatch402ErrorBatchObjects(
            bucketsObjectsBatch402ErrorBatchObjectsValue);
        else if (TryGetBucketsObjectsBatch404ErrorBatchObjects(
            out var bucketsObjectsBatch404ErrorBatchObjectsValue)) onBucketsObjectsBatch404ErrorBatchObjects(
            bucketsObjectsBatch404ErrorBatchObjectsValue);
        else if (TryGetBucketsObjectsBatch429ErrorBatchObjects(
            out var bucketsObjectsBatch429ErrorBatchObjectsValue)) onBucketsObjectsBatch429ErrorBatchObjects(
            bucketsObjectsBatch429ErrorBatchObjectsValue);
        else if (TryGetBucketsObjectsBatch500ErrorBatchObjects(
            out var bucketsObjectsBatch500ErrorBatchObjectsValue)) onBucketsObjectsBatch500ErrorBatchObjects(
            bucketsObjectsBatch500ErrorBatchObjectsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchObjectsError)} holds no value.");
    }

    private static Task<BatchObjectsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BucketsObjectsBatch400ErrorBatchObjects>().As(
                AsBucketsObjectsBatch400ErrorBatchObjects),
            401 => response.Json<BucketsObjectsBatch401ErrorBatchObjects>().As(
                AsBucketsObjectsBatch401ErrorBatchObjects),
            402 => response.Json<BucketsObjectsBatch402ErrorBatchObjects>().As(
                AsBucketsObjectsBatch402ErrorBatchObjects),
            404 => response.Json<BucketsObjectsBatch404ErrorBatchObjects>().As(
                AsBucketsObjectsBatch404ErrorBatchObjects),
            429 => response.Json<BucketsObjectsBatch429ErrorBatchObjects>().As(
                AsBucketsObjectsBatch429ErrorBatchObjects),
            500 => response.Json<BucketsObjectsBatch500ErrorBatchObjects>().As(
                AsBucketsObjectsBatch500ErrorBatchObjects),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchObjectsError> Response { get; } = new(Create);
}
