<!-- Generated file — do not edit; regenerated with the SDK. -->

# Daemon — operations

Accessor: `client.Daemon` · Source: `src/AmazonEcs/Api/Daemon.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDaemon

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDaemon(CreateDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDaemonError>> CreateDaemonAsResult(CreateDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDaemonError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDaemonOperationRequest` | `src/AmazonEcs/Requests/Daemon/CreateDaemonOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceDaemonApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceDaemonApi.cs` |
| `CreateDaemonError` | `src/AmazonEcs/Errors/CreateDaemonError.cs` |

### DeleteDaemon

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDaemon(DeleteDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDaemonError>> DeleteDaemonAsResult(DeleteDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDaemonError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDaemonOperationRequest` | `src/AmazonEcs/Requests/Daemon/DeleteDaemonOperationRequest.cs` |
| `XAmzTargetDeleteDaemon` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteDaemon.cs` |
| `DeleteDaemonError` | `src/AmazonEcs/Errors/DeleteDaemonError.cs` |

### DescribeDaemon

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDaemon(DescribeDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDaemonError>> DescribeDaemonAsResult(DescribeDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDaemonError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDaemonOperationRequest` | `src/AmazonEcs/Requests/Daemon/DescribeDaemonOperationRequest.cs` |
| `XAmzTargetDescribeDaemon` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeDaemon.cs` |
| `DescribeDaemonError` | `src/AmazonEcs/Errors/DescribeDaemonError.cs` |

### ListDaemons

- **Auth**: `options.Sigv4`
- **Signature**: `ListDaemons(ListDaemonsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDaemonsError>> ListDaemonsAsResult(ListDaemonsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDaemonsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDaemonsOperationRequest` | `src/AmazonEcs/Requests/Daemon/ListDaemonsOperationRequest.cs` |
| `XAmzTargetListDaemons` | `src/AmazonEcs/Models/Enums/XAmzTargetListDaemons.cs` |
| `ListDaemonsError` | `src/AmazonEcs/Errors/ListDaemonsError.cs` |

### UpdateDaemon

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDaemon(UpdateDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDaemonError>> UpdateDaemonAsResult(UpdateDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDaemonError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDaemonOperationRequest` | `src/AmazonEcs/Requests/Daemon/UpdateDaemonOperationRequest.cs` |
| `XAmzTargetUpdateDaemon` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateDaemon.cs` |
| `UpdateDaemonError` | `src/AmazonEcs/Errors/UpdateDaemonError.cs` |

