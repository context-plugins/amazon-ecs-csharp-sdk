<!-- Generated file — do not edit; regenerated with the SDK. -->

# AttributeApi — operations

Accessor: `client.AttributeApi` · Source: `src/AmazonEcs/Api/AttributeApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAttributes(DeleteAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAttributesError>> DeleteAttributesAsResult(DeleteAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAttributesOperationRequest` | `src/AmazonEcs/Requests/AttributeApi/DeleteAttributesOperationRequest.cs` |
| `XAmzTargetDeleteAttributes` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteAttributes.cs` |
| `DeleteAttributesError` | `src/AmazonEcs/Errors/DeleteAttributesError.cs` |

### ListAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttributes(ListAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAttributesError>> ListAttributesAsResult(ListAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttributesOperationRequest` | `src/AmazonEcs/Requests/AttributeApi/ListAttributesOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceAttributeApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceAttributeApi.cs` |
| `ListAttributesError` | `src/AmazonEcs/Errors/ListAttributesError.cs` |

### PutAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `PutAttributes(PutAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAttributesError>> PutAttributesAsResult(PutAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAttributesOperationRequest` | `src/AmazonEcs/Requests/AttributeApi/PutAttributesOperationRequest.cs` |
| `XAmzTargetPutAttributes` | `src/AmazonEcs/Models/Enums/XAmzTargetPutAttributes.cs` |
| `PutAttributesError` | `src/AmazonEcs/Errors/PutAttributesError.cs` |

