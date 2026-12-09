<!-- Generated file — do not edit; regenerated with the SDK. -->

# Blocks — operations

Accessor: `client.Blocks` · Source: `src/CosmicjsCom/Api/Blocks.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListBlocks

- **Auth**: `options.ReadKey`
- **Signature**: `ListBlocks(ListBlocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `pretty` ← `Pretty`
- **Returns**: `BlocksResponse`
- **Error**: `ApiException<ListBlocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsBlocks401ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks401ErrorListBlocks? value)` [401] · `TryGetBucketsBlocks402ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks402ErrorListBlocks? value)` [402] · `TryGetBucketsBlocks404ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks404ErrorListBlocks? value)` [404] · `TryGetBucketsBlocks429ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks429ErrorListBlocks? value)` [429] · `TryGetBucketsBlocks500ErrorListBlocks([NotNullWhen(true)] out BucketsBlocks500ErrorListBlocks? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBlocksRequest` | `src/CosmicjsCom/Requests/Blocks/ListBlocksRequest.cs` |
| `BlocksResponse` | `src/CosmicjsCom/Models/BlocksResponse.cs` |
| `ListBlocksError` | `src/CosmicjsCom/Errors/ListBlocksError.cs` |
| `BucketsBlocks401ErrorListBlocks` | `src/CosmicjsCom/Models/BucketsBlocks401ErrorListBlocks.cs` |
| `BucketsBlocks402ErrorListBlocks` | `src/CosmicjsCom/Models/BucketsBlocks402ErrorListBlocks.cs` |
| `BucketsBlocks404ErrorListBlocks` | `src/CosmicjsCom/Models/BucketsBlocks404ErrorListBlocks.cs` |
| `BucketsBlocks429ErrorListBlocks` | `src/CosmicjsCom/Models/BucketsBlocks429ErrorListBlocks.cs` |
| `BucketsBlocks500ErrorListBlocks` | `src/CosmicjsCom/Models/BucketsBlocks500ErrorListBlocks.cs` |

