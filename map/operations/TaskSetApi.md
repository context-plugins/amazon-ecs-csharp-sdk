<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskSetApi — operations

Accessor: `client.TaskSetApi` · Source: `src/AmazonEcs/Api/TaskSetApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTaskSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTaskSet(CreateTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateTaskSetError>> CreateTaskSetAsResult(CreateTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTaskSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTaskSetOperationRequest` | `src/AmazonEcs/Requests/TaskSetApi/CreateTaskSetOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceTaskSetApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceTaskSetApi.cs` |
| `CreateTaskSetError` | `src/AmazonEcs/Errors/CreateTaskSetError.cs` |

### DeleteTaskSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTaskSet(DeleteTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteTaskSetError>> DeleteTaskSetAsResult(DeleteTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTaskSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTaskSetOperationRequest` | `src/AmazonEcs/Requests/TaskSetApi/DeleteTaskSetOperationRequest.cs` |
| `XAmzTargetDeleteTaskSet` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteTaskSet.cs` |
| `DeleteTaskSetError` | `src/AmazonEcs/Errors/DeleteTaskSetError.cs` |

### DescribeTaskSets

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTaskSets(DescribeTaskSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTaskSetsError>> DescribeTaskSetsAsResult(DescribeTaskSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTaskSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTaskSetsOperationRequest` | `src/AmazonEcs/Requests/TaskSetApi/DescribeTaskSetsOperationRequest.cs` |
| `XAmzTargetDescribeTaskSets` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeTaskSets.cs` |
| `DescribeTaskSetsError` | `src/AmazonEcs/Errors/DescribeTaskSetsError.cs` |

### UpdateTaskSet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTaskSet(UpdateTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateTaskSetError>> UpdateTaskSetAsResult(UpdateTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTaskSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskSetOperationRequest` | `src/AmazonEcs/Requests/TaskSetApi/UpdateTaskSetOperationRequest.cs` |
| `XAmzTargetUpdateTaskSet` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateTaskSet.cs` |
| `UpdateTaskSetError` | `src/AmazonEcs/Errors/UpdateTaskSetError.cs` |

