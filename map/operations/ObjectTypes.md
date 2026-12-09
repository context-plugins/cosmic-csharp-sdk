<!-- Generated file — do not edit; regenerated with the SDK. -->

# ObjectTypes — operations

Accessor: `client.ObjectTypes` · Source: `src/CosmicjsCom/Api/ObjectTypes.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateObjectType

- **Auth**: `options.WriteKey`
- **Signature**: `CreateObjectType(CreateObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `Body`
- **Returns**: `ObjectTypeResponse`
- **Error**: `ApiException<CreateObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectTypes400ErrorModel([NotNullWhen(true)] out BucketsObjectTypes400ErrorModel? value)` [400] · `TryGetBucketsObjectTypes401ErrorModel([NotNullWhen(true)] out BucketsObjectTypes401ErrorModel? value)` [401] · `TryGetBucketsObjectTypes402ErrorModel([NotNullWhen(true)] out BucketsObjectTypes402ErrorModel? value)` [402] · `TryGetBucketsObjectTypes404ErrorModel([NotNullWhen(true)] out BucketsObjectTypes404ErrorModel? value)` [404] · `TryGetBucketsObjectTypes429ErrorModel([NotNullWhen(true)] out BucketsObjectTypes429ErrorModel? value)` [429] · `TryGetBucketsObjectTypes500ErrorModel([NotNullWhen(true)] out BucketsObjectTypes500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateObjectTypeRequest` | `src/CosmicjsCom/Requests/ObjectTypes/CreateObjectTypeRequest.cs` |
| `ObjectTypeCreate` | `src/CosmicjsCom/Models/ObjectTypeCreate.cs` |
| `ObjectTypeResponse` | `src/CosmicjsCom/Models/ObjectTypeResponse.cs` |
| `CreateObjectTypeError` | `src/CosmicjsCom/Errors/CreateObjectTypeError.cs` |
| `BucketsObjectTypes400ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes400ErrorModel.cs` |
| `BucketsObjectTypes401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes401ErrorModel.cs` |
| `BucketsObjectTypes402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes402ErrorModel.cs` |
| `BucketsObjectTypes404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes404ErrorModel.cs` |
| `BucketsObjectTypes429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes429ErrorModel.cs` |
| `BucketsObjectTypes500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes500ErrorModel.cs` |

### DeleteObjectType

- **Auth**: `options.WriteKey`
- **Signature**: `DeleteObjectType(DeleteObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `TypeSlug`
- **Query params (wire ← C#)**: `trigger_webhook` ← `TriggerWebhook`
- **Returns**: `BucketsObjectTypesResponse`
- **Error**: `ApiException<DeleteObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectTypes401ErrorModel([NotNullWhen(true)] out BucketsObjectTypes401ErrorModel? value)` [401] · `TryGetBucketsObjectTypes402ErrorModel([NotNullWhen(true)] out BucketsObjectTypes402ErrorModel? value)` [402] · `TryGetBucketsObjectTypes404ErrorModel([NotNullWhen(true)] out BucketsObjectTypes404ErrorModel? value)` [404] · `TryGetBucketsObjectTypes429ErrorModel([NotNullWhen(true)] out BucketsObjectTypes429ErrorModel? value)` [429] · `TryGetBucketsObjectTypes500ErrorModel([NotNullWhen(true)] out BucketsObjectTypes500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteObjectTypeRequest` | `src/CosmicjsCom/Requests/ObjectTypes/DeleteObjectTypeRequest.cs` |
| `BucketsObjectTypesResponse` | `src/CosmicjsCom/Models/BucketsObjectTypesResponse.cs` |
| `DeleteObjectTypeError` | `src/CosmicjsCom/Errors/DeleteObjectTypeError.cs` |
| `BucketsObjectTypes401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes401ErrorModel.cs` |
| `BucketsObjectTypes402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes402ErrorModel.cs` |
| `BucketsObjectTypes404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes404ErrorModel.cs` |
| `BucketsObjectTypes429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes429ErrorModel.cs` |
| `BucketsObjectTypes500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes500ErrorModel.cs` |

### GetObjectType

- **Auth**: `options.ReadKey`
- **Signature**: `GetObjectType(GetObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `TypeSlug`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `pretty` ← `Pretty`
- **Returns**: `ObjectTypeResponse`
- **Error**: `ApiException<GetObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectTypes401ErrorModel([NotNullWhen(true)] out BucketsObjectTypes401ErrorModel? value)` [401] · `TryGetBucketsObjectTypes402ErrorModel([NotNullWhen(true)] out BucketsObjectTypes402ErrorModel? value)` [402] · `TryGetBucketsObjectTypes404ErrorModel([NotNullWhen(true)] out BucketsObjectTypes404ErrorModel? value)` [404] · `TryGetBucketsObjectTypes429ErrorModel([NotNullWhen(true)] out BucketsObjectTypes429ErrorModel? value)` [429] · `TryGetBucketsObjectTypes500ErrorModel([NotNullWhen(true)] out BucketsObjectTypes500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetObjectTypeRequest` | `src/CosmicjsCom/Requests/ObjectTypes/GetObjectTypeRequest.cs` |
| `ObjectTypeResponse` | `src/CosmicjsCom/Models/ObjectTypeResponse.cs` |
| `GetObjectTypeError` | `src/CosmicjsCom/Errors/GetObjectTypeError.cs` |
| `BucketsObjectTypes401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes401ErrorModel.cs` |
| `BucketsObjectTypes402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes402ErrorModel.cs` |
| `BucketsObjectTypes404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes404ErrorModel.cs` |
| `BucketsObjectTypes429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes429ErrorModel.cs` |
| `BucketsObjectTypes500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes500ErrorModel.cs` |

### ListObjectTypes

- **Auth**: `options.ReadKey`
- **Signature**: `ListObjectTypes(ListObjectTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `pretty` ← `Pretty`
- **Returns**: `ObjectTypeListResponse`
- **Error**: `ApiException<ListObjectTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectTypes401ErrorModel([NotNullWhen(true)] out BucketsObjectTypes401ErrorModel? value)` [401] · `TryGetBucketsObjectTypes402ErrorModel([NotNullWhen(true)] out BucketsObjectTypes402ErrorModel? value)` [402] · `TryGetBucketsObjectTypes404ErrorModel([NotNullWhen(true)] out BucketsObjectTypes404ErrorModel? value)` [404] · `TryGetBucketsObjectTypes429ErrorModel([NotNullWhen(true)] out BucketsObjectTypes429ErrorModel? value)` [429] · `TryGetBucketsObjectTypes500ErrorModel([NotNullWhen(true)] out BucketsObjectTypes500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListObjectTypesRequest` | `src/CosmicjsCom/Requests/ObjectTypes/ListObjectTypesRequest.cs` |
| `ObjectTypeListResponse` | `src/CosmicjsCom/Models/ObjectTypeListResponse.cs` |
| `ListObjectTypesError` | `src/CosmicjsCom/Errors/ListObjectTypesError.cs` |
| `BucketsObjectTypes401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes401ErrorModel.cs` |
| `BucketsObjectTypes402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes402ErrorModel.cs` |
| `BucketsObjectTypes404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes404ErrorModel.cs` |
| `BucketsObjectTypes429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes429ErrorModel.cs` |
| `BucketsObjectTypes500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes500ErrorModel.cs` |

### UpdateObjectType

- **Auth**: `options.WriteKey`
- **Signature**: `UpdateObjectType(UpdateObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `TypeSlug`, `Body`
- **Returns**: `ObjectTypeResponse`
- **Error**: `ApiException<UpdateObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectTypes400ErrorModel([NotNullWhen(true)] out BucketsObjectTypes400ErrorModel? value)` [400] · `TryGetBucketsObjectTypes401ErrorModel([NotNullWhen(true)] out BucketsObjectTypes401ErrorModel? value)` [401] · `TryGetBucketsObjectTypes402ErrorModel([NotNullWhen(true)] out BucketsObjectTypes402ErrorModel? value)` [402] · `TryGetBucketsObjectTypes404ErrorModel([NotNullWhen(true)] out BucketsObjectTypes404ErrorModel? value)` [404] · `TryGetBucketsObjectTypes429ErrorModel([NotNullWhen(true)] out BucketsObjectTypes429ErrorModel? value)` [429] · `TryGetBucketsObjectTypes500ErrorModel([NotNullWhen(true)] out BucketsObjectTypes500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateObjectTypeRequest` | `src/CosmicjsCom/Requests/ObjectTypes/UpdateObjectTypeRequest.cs` |
| `BucketsObjectTypesRequestUpdateObjectType` | `src/CosmicjsCom/Models/BucketsObjectTypesRequestUpdateObjectType.cs` |
| `ObjectTypeResponse` | `src/CosmicjsCom/Models/ObjectTypeResponse.cs` |
| `UpdateObjectTypeError` | `src/CosmicjsCom/Errors/UpdateObjectTypeError.cs` |
| `BucketsObjectTypes400ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes400ErrorModel.cs` |
| `BucketsObjectTypes401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes401ErrorModel.cs` |
| `BucketsObjectTypes402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes402ErrorModel.cs` |
| `BucketsObjectTypes404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes404ErrorModel.cs` |
| `BucketsObjectTypes429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes429ErrorModel.cs` |
| `BucketsObjectTypes500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectTypes500ErrorModel.cs` |

