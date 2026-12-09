using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class ListBlocksError : ApiError
{
    private readonly Optional<BucketsBlocks401ErrorListBlocks> _bucketsBlocks401ErrorListBlocksValue;

    private readonly Optional<BucketsBlocks402ErrorListBlocks> _bucketsBlocks402ErrorListBlocksValue;

    private readonly Optional<BucketsBlocks404ErrorListBlocks> _bucketsBlocks404ErrorListBlocksValue;

    private readonly Optional<BucketsBlocks429ErrorListBlocks> _bucketsBlocks429ErrorListBlocksValue;

    private readonly Optional<BucketsBlocks500ErrorListBlocks> _bucketsBlocks500ErrorListBlocksValue;

    private ListBlocksError(Optional<BucketsBlocks401ErrorListBlocks> bucketsBlocks401ErrorListBlocksValue,
        Optional<BucketsBlocks402ErrorListBlocks> bucketsBlocks402ErrorListBlocksValue,
        Optional<BucketsBlocks404ErrorListBlocks> bucketsBlocks404ErrorListBlocksValue,
        Optional<BucketsBlocks429ErrorListBlocks> bucketsBlocks429ErrorListBlocksValue,
        Optional<BucketsBlocks500ErrorListBlocks> bucketsBlocks500ErrorListBlocksValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bucketsBlocks401ErrorListBlocksValue = bucketsBlocks401ErrorListBlocksValue;
        _bucketsBlocks402ErrorListBlocksValue = bucketsBlocks402ErrorListBlocksValue;
        _bucketsBlocks404ErrorListBlocksValue = bucketsBlocks404ErrorListBlocksValue;
        _bucketsBlocks429ErrorListBlocksValue = bucketsBlocks429ErrorListBlocksValue;
        _bucketsBlocks500ErrorListBlocksValue = bucketsBlocks500ErrorListBlocksValue;
    }

    private static ListBlocksError AsBucketsBlocks401ErrorListBlocks(BucketsBlocks401ErrorListBlocks value) =>
        new(Optional<BucketsBlocks401ErrorListBlocks>.Some(value), default, default, default, default, default);

    private static ListBlocksError AsBucketsBlocks402ErrorListBlocks(BucketsBlocks402ErrorListBlocks value) =>
        new(default, Optional<BucketsBlocks402ErrorListBlocks>.Some(value), default, default, default, default);

    private static ListBlocksError AsBucketsBlocks404ErrorListBlocks(BucketsBlocks404ErrorListBlocks value) =>
        new(default, default, Optional<BucketsBlocks404ErrorListBlocks>.Some(value), default, default, default);

    private static ListBlocksError AsBucketsBlocks429ErrorListBlocks(BucketsBlocks429ErrorListBlocks value) =>
        new(default, default, default, Optional<BucketsBlocks429ErrorListBlocks>.Some(value), default, default);

    private static ListBlocksError AsBucketsBlocks500ErrorListBlocks(BucketsBlocks500ErrorListBlocks value) =>
        new(default, default, default, default, Optional<BucketsBlocks500ErrorListBlocks>.Some(value), default);

    private static ListBlocksError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBucketsBlocks401ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks401ErrorListBlocks? value) =>
        _bucketsBlocks401ErrorListBlocksValue.TryGetValue(out value);

    public bool TryGetBucketsBlocks402ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks402ErrorListBlocks? value) =>
        _bucketsBlocks402ErrorListBlocksValue.TryGetValue(out value);

    public bool TryGetBucketsBlocks404ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks404ErrorListBlocks? value) =>
        _bucketsBlocks404ErrorListBlocksValue.TryGetValue(out value);

    public bool TryGetBucketsBlocks429ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks429ErrorListBlocks? value) =>
        _bucketsBlocks429ErrorListBlocksValue.TryGetValue(out value);

    public bool TryGetBucketsBlocks500ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks500ErrorListBlocks? value) =>
        _bucketsBlocks500ErrorListBlocksValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BucketsBlocks401ErrorListBlocks, TResult> onBucketsBlocks401ErrorListBlocks,
        Func<BucketsBlocks402ErrorListBlocks, TResult> onBucketsBlocks402ErrorListBlocks,
        Func<BucketsBlocks404ErrorListBlocks, TResult> onBucketsBlocks404ErrorListBlocks,
        Func<BucketsBlocks429ErrorListBlocks, TResult> onBucketsBlocks429ErrorListBlocks,
        Func<BucketsBlocks500ErrorListBlocks, TResult> onBucketsBlocks500ErrorListBlocks,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBucketsBlocks401ErrorListBlocks(
                out var bucketsBlocks401ErrorListBlocksValue) => onBucketsBlocks401ErrorListBlocks(
                bucketsBlocks401ErrorListBlocksValue),
            _ when TryGetBucketsBlocks402ErrorListBlocks(
                out var bucketsBlocks402ErrorListBlocksValue) => onBucketsBlocks402ErrorListBlocks(
                bucketsBlocks402ErrorListBlocksValue),
            _ when TryGetBucketsBlocks404ErrorListBlocks(
                out var bucketsBlocks404ErrorListBlocksValue) => onBucketsBlocks404ErrorListBlocks(
                bucketsBlocks404ErrorListBlocksValue),
            _ when TryGetBucketsBlocks429ErrorListBlocks(
                out var bucketsBlocks429ErrorListBlocksValue) => onBucketsBlocks429ErrorListBlocks(
                bucketsBlocks429ErrorListBlocksValue),
            _ when TryGetBucketsBlocks500ErrorListBlocks(
                out var bucketsBlocks500ErrorListBlocksValue) => onBucketsBlocks500ErrorListBlocks(
                bucketsBlocks500ErrorListBlocksValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListBlocksError)} holds no value.")
        };

    public void Match(Action<BucketsBlocks401ErrorListBlocks> onBucketsBlocks401ErrorListBlocks,
        Action<BucketsBlocks402ErrorListBlocks> onBucketsBlocks402ErrorListBlocks,
        Action<BucketsBlocks404ErrorListBlocks> onBucketsBlocks404ErrorListBlocks,
        Action<BucketsBlocks429ErrorListBlocks> onBucketsBlocks429ErrorListBlocks,
        Action<BucketsBlocks500ErrorListBlocks> onBucketsBlocks500ErrorListBlocks,
        Action<RawError> otherwise)
    {
        if (TryGetBucketsBlocks401ErrorListBlocks(
            out var bucketsBlocks401ErrorListBlocksValue)) onBucketsBlocks401ErrorListBlocks(
            bucketsBlocks401ErrorListBlocksValue);
        else if (TryGetBucketsBlocks402ErrorListBlocks(
            out var bucketsBlocks402ErrorListBlocksValue)) onBucketsBlocks402ErrorListBlocks(
            bucketsBlocks402ErrorListBlocksValue);
        else if (TryGetBucketsBlocks404ErrorListBlocks(
            out var bucketsBlocks404ErrorListBlocksValue)) onBucketsBlocks404ErrorListBlocks(
            bucketsBlocks404ErrorListBlocksValue);
        else if (TryGetBucketsBlocks429ErrorListBlocks(
            out var bucketsBlocks429ErrorListBlocksValue)) onBucketsBlocks429ErrorListBlocks(
            bucketsBlocks429ErrorListBlocksValue);
        else if (TryGetBucketsBlocks500ErrorListBlocks(
            out var bucketsBlocks500ErrorListBlocksValue)) onBucketsBlocks500ErrorListBlocks(
            bucketsBlocks500ErrorListBlocksValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListBlocksError)} holds no value.");
    }

    private static Task<ListBlocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<BucketsBlocks401ErrorListBlocks>().As(AsBucketsBlocks401ErrorListBlocks),
            402 => response.Json<BucketsBlocks402ErrorListBlocks>().As(AsBucketsBlocks402ErrorListBlocks),
            404 => response.Json<BucketsBlocks404ErrorListBlocks>().As(AsBucketsBlocks404ErrorListBlocks),
            429 => response.Json<BucketsBlocks429ErrorListBlocks>().As(AsBucketsBlocks429ErrorListBlocks),
            500 => response.Json<BucketsBlocks500ErrorListBlocks>().As(AsBucketsBlocks500ErrorListBlocks),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListBlocksError> Response { get; } = new(Create);
}
