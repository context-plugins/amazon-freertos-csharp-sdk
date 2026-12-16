<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonFreertos/Api/Tags.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.AwsSigV4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `TagsResponse`
- **Result**: `Task<ApiResult<TagsResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonFreertos/Requests/Tags/ListTagsForResourceRequest.cs` |
| `TagsResponse` | `src/AmazonFreertos/Models/TagsResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonFreertos/Errors/ListTagsForResourceError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

### TagResource

- **Auth**: `options.AwsSigV4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonFreertos/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonFreertos/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonFreertos/Errors/TagResourceError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

