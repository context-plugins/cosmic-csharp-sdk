using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class UpdateObjectTypeError : ApiError
{
    private readonly Optional<BucketsObjectTypes400ErrorModel> _bucketsObjectTypes400ErrorModelValue;

    private readonly Optional<BucketsObjectTypes401ErrorModel> _bucketsObjectTypes401ErrorModelValue;

    private readonly Optional<BucketsObjectTypes402ErrorModel> _bucketsObjectTypes402ErrorModelValue;

    private readonly Optional<BucketsObjectTypes404ErrorModel> _bucketsObjectTypes404ErrorModelValue;

    private readonly Optional<BucketsObjectTypes429ErrorModel> _bucketsObjectTypes429ErrorModelValue;

    private readonly Optional<BucketsObjectTypes500ErrorModel> _bucketsObjectTypes500ErrorModelValue;

    private UpdateObjectTypeError(Optional<BucketsObjectTypes400ErrorModel> bucketsObjectTypes400ErrorModelValue,
        Optional<BucketsObjectTypes401ErrorModel> bucketsObjectTypes401ErrorModelValue,
        Optional<BucketsObjectTypes402ErrorModel> bucketsObjectTypes402ErrorModelValue,
        Optional<BucketsObjectTypes404ErrorModel> bucketsObjectTypes404ErrorModelValue,
        Optional<BucketsObjectTypes429ErrorModel> bucketsObjectTypes429ErrorModelValue,
        Optional<BucketsObjectTypes500ErrorModel> bucketsObjectTypes500ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bucketsObjectTypes400ErrorModelValue = bucketsObjectTypes400ErrorModelValue;
        _bucketsObjectTypes401ErrorModelValue = bucketsObjectTypes401ErrorModelValue;
        _bucketsObjectTypes402ErrorModelValue = bucketsObjectTypes402ErrorModelValue;
        _bucketsObjectTypes404ErrorModelValue = bucketsObjectTypes404ErrorModelValue;
        _bucketsObjectTypes429ErrorModelValue = bucketsObjectTypes429ErrorModelValue;
        _bucketsObjectTypes500ErrorModelValue = bucketsObjectTypes500ErrorModelValue;
    }

    private static UpdateObjectTypeError AsBucketsObjectTypes400ErrorModel(BucketsObjectTypes400ErrorModel value) =>
        new(
            Optional<BucketsObjectTypes400ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateObjectTypeError AsBucketsObjectTypes401ErrorModel(BucketsObjectTypes401ErrorModel value) =>
        new(
            default,
            Optional<BucketsObjectTypes401ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static UpdateObjectTypeError AsBucketsObjectTypes402ErrorModel(BucketsObjectTypes402ErrorModel value) =>
        new(
            default,
            default,
            Optional<BucketsObjectTypes402ErrorModel>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateObjectTypeError AsBucketsObjectTypes404ErrorModel(BucketsObjectTypes404ErrorModel value) =>
        new(
            default,
            default,
            default,
            Optional<BucketsObjectTypes404ErrorModel>.Some(value),
            default,
            default,
            default);

    private static UpdateObjectTypeError AsBucketsObjectTypes429ErrorModel(BucketsObjectTypes429ErrorModel value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<BucketsObjectTypes429ErrorModel>.Some(value),
            default,
            default);

    private static UpdateObjectTypeError AsBucketsObjectTypes500ErrorModel(BucketsObjectTypes500ErrorModel value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<BucketsObjectTypes500ErrorModel>.Some(value),
            default);

    private static UpdateObjectTypeError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBucketsObjectTypes400ErrorModel([NotNullWhen(true)] out BucketsObjectTypes400ErrorModel? value) =>
        _bucketsObjectTypes400ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectTypes401ErrorModel([NotNullWhen(true)] out BucketsObjectTypes401ErrorModel? value) =>
        _bucketsObjectTypes401ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectTypes402ErrorModel([NotNullWhen(true)] out BucketsObjectTypes402ErrorModel? value) =>
        _bucketsObjectTypes402ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectTypes404ErrorModel([NotNullWhen(true)] out BucketsObjectTypes404ErrorModel? value) =>
        _bucketsObjectTypes404ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectTypes429ErrorModel([NotNullWhen(true)] out BucketsObjectTypes429ErrorModel? value) =>
        _bucketsObjectTypes429ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectTypes500ErrorModel([NotNullWhen(true)] out BucketsObjectTypes500ErrorModel? value) =>
        _bucketsObjectTypes500ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BucketsObjectTypes400ErrorModel, TResult> onBucketsObjectTypes400ErrorModel,
        Func<BucketsObjectTypes401ErrorModel, TResult> onBucketsObjectTypes401ErrorModel,
        Func<BucketsObjectTypes402ErrorModel, TResult> onBucketsObjectTypes402ErrorModel,
        Func<BucketsObjectTypes404ErrorModel, TResult> onBucketsObjectTypes404ErrorModel,
        Func<BucketsObjectTypes429ErrorModel, TResult> onBucketsObjectTypes429ErrorModel,
        Func<BucketsObjectTypes500ErrorModel, TResult> onBucketsObjectTypes500ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBucketsObjectTypes400ErrorModel(
                out var bucketsObjectTypes400ErrorModelValue) => onBucketsObjectTypes400ErrorModel(
                bucketsObjectTypes400ErrorModelValue),
            _ when TryGetBucketsObjectTypes401ErrorModel(
                out var bucketsObjectTypes401ErrorModelValue) => onBucketsObjectTypes401ErrorModel(
                bucketsObjectTypes401ErrorModelValue),
            _ when TryGetBucketsObjectTypes402ErrorModel(
                out var bucketsObjectTypes402ErrorModelValue) => onBucketsObjectTypes402ErrorModel(
                bucketsObjectTypes402ErrorModelValue),
            _ when TryGetBucketsObjectTypes404ErrorModel(
                out var bucketsObjectTypes404ErrorModelValue) => onBucketsObjectTypes404ErrorModel(
                bucketsObjectTypes404ErrorModelValue),
            _ when TryGetBucketsObjectTypes429ErrorModel(
                out var bucketsObjectTypes429ErrorModelValue) => onBucketsObjectTypes429ErrorModel(
                bucketsObjectTypes429ErrorModelValue),
            _ when TryGetBucketsObjectTypes500ErrorModel(
                out var bucketsObjectTypes500ErrorModelValue) => onBucketsObjectTypes500ErrorModel(
                bucketsObjectTypes500ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateObjectTypeError)} holds no value.")
        };

    public void Match(Action<BucketsObjectTypes400ErrorModel> onBucketsObjectTypes400ErrorModel,
        Action<BucketsObjectTypes401ErrorModel> onBucketsObjectTypes401ErrorModel,
        Action<BucketsObjectTypes402ErrorModel> onBucketsObjectTypes402ErrorModel,
        Action<BucketsObjectTypes404ErrorModel> onBucketsObjectTypes404ErrorModel,
        Action<BucketsObjectTypes429ErrorModel> onBucketsObjectTypes429ErrorModel,
        Action<BucketsObjectTypes500ErrorModel> onBucketsObjectTypes500ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetBucketsObjectTypes400ErrorModel(
            out var bucketsObjectTypes400ErrorModelValue)) onBucketsObjectTypes400ErrorModel(
            bucketsObjectTypes400ErrorModelValue);
        else if (TryGetBucketsObjectTypes401ErrorModel(
            out var bucketsObjectTypes401ErrorModelValue)) onBucketsObjectTypes401ErrorModel(
            bucketsObjectTypes401ErrorModelValue);
        else if (TryGetBucketsObjectTypes402ErrorModel(
            out var bucketsObjectTypes402ErrorModelValue)) onBucketsObjectTypes402ErrorModel(
            bucketsObjectTypes402ErrorModelValue);
        else if (TryGetBucketsObjectTypes404ErrorModel(
            out var bucketsObjectTypes404ErrorModelValue)) onBucketsObjectTypes404ErrorModel(
            bucketsObjectTypes404ErrorModelValue);
        else if (TryGetBucketsObjectTypes429ErrorModel(
            out var bucketsObjectTypes429ErrorModelValue)) onBucketsObjectTypes429ErrorModel(
            bucketsObjectTypes429ErrorModelValue);
        else if (TryGetBucketsObjectTypes500ErrorModel(
            out var bucketsObjectTypes500ErrorModelValue)) onBucketsObjectTypes500ErrorModel(
            bucketsObjectTypes500ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateObjectTypeError)} holds no value.");
    }

    private static Task<UpdateObjectTypeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BucketsObjectTypes400ErrorModel>().As(AsBucketsObjectTypes400ErrorModel),
            401 => response.Json<BucketsObjectTypes401ErrorModel>().As(AsBucketsObjectTypes401ErrorModel),
            402 => response.Json<BucketsObjectTypes402ErrorModel>().As(AsBucketsObjectTypes402ErrorModel),
            404 => response.Json<BucketsObjectTypes404ErrorModel>().As(AsBucketsObjectTypes404ErrorModel),
            429 => response.Json<BucketsObjectTypes429ErrorModel>().As(AsBucketsObjectTypes429ErrorModel),
            500 => response.Json<BucketsObjectTypes500ErrorModel>().As(AsBucketsObjectTypes500ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateObjectTypeError> Response { get; } = new(Create);
}
