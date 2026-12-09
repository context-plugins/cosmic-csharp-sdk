<!-- Generated file — do not edit; regenerated with the SDK. -->

# StatusApi — operations

Accessor: `client.StatusApi` · Source: `src/CosmicjsCom/Api/StatusApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetOpenApiSpec

- **Signature**: `GetOpenApiSpec(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `OpenapiJsonResponseGetOpenApiSpec`
- **Error**: `ApiException<GetOpenApiSpecError>` — **Case A (typed)**
- **Error accessors**: `TryGetOpenapiJson500ErrorGetOpenApiSpec([NotNullWhen(true)] out OpenapiJson500ErrorGetOpenApiSpec? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpenapiJsonResponseGetOpenApiSpec` | `src/CosmicjsCom/Models/OpenapiJsonResponseGetOpenApiSpec.cs` |
| `GetOpenApiSpecError` | `src/CosmicjsCom/Errors/GetOpenApiSpecError.cs` |
| `OpenapiJson500ErrorGetOpenApiSpec` | `src/CosmicjsCom/Models/OpenapiJson500ErrorGetOpenApiSpec.cs` |

### GetStatus

- **Signature**: `GetStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StatusResponse`
- **Error**: `ApiException<GetStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetStatus500ErrorGetStatus([NotNullWhen(true)] out Status500ErrorGetStatus? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StatusResponse` | `src/CosmicjsCom/Models/StatusResponse.cs` |
| `GetStatusError` | `src/CosmicjsCom/Errors/GetStatusError.cs` |
| `Status500ErrorGetStatus` | `src/CosmicjsCom/Models/Status500ErrorGetStatus.cs` |

