<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tasks — operations

Accessor: `client.Tasks` · Source: `src/AmazonEcs/Api/Tasks.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeTasks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTasks(DescribeTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTasksError>> DescribeTasksAsResult(DescribeTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTasksOperationRequest` | `src/AmazonEcs/Requests/Tasks/DescribeTasksOperationRequest.cs` |
| `XAmzTargetDescribeTasks` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeTasks.cs` |
| `DescribeTasksError` | `src/AmazonEcs/Errors/DescribeTasksError.cs` |

### ExecuteCommand2

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteCommand2(ExecuteCommand2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ExecuteCommand2Error>> ExecuteCommand2AsResult(ExecuteCommand2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteCommand2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteCommand2Request` | `src/AmazonEcs/Requests/Tasks/ExecuteCommand2Request.cs` |
| `XAmzTargetExecuteCommand` | `src/AmazonEcs/Models/Enums/XAmzTargetExecuteCommand.cs` |
| `ExecuteCommand2Error` | `src/AmazonEcs/Errors/ExecuteCommand2Error.cs` |

### ListTagsForResource4

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource4(ListTagsForResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResource4Error>> ListTagsForResource4AsResult(ListTagsForResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource4Request` | `src/AmazonEcs/Requests/Tasks/ListTagsForResource4Request.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonEcs/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResource4Error` | `src/AmazonEcs/Errors/ListTagsForResource4Error.cs` |

### ListTasks

- **Auth**: `options.Sigv4`
- **Signature**: `ListTasks(ListTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTasksError>> ListTasksAsResult(ListTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTasksOperationRequest` | `src/AmazonEcs/Requests/Tasks/ListTasksOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceTasksApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceTasksApi.cs` |
| `ListTasksError` | `src/AmazonEcs/Errors/ListTasksError.cs` |

### RunTask

- **Auth**: `options.Sigv4`
- **Signature**: `RunTask(RunTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RunTaskError>> RunTaskAsResult(RunTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RunTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RunTaskOperationRequest` | `src/AmazonEcs/Requests/Tasks/RunTaskOperationRequest.cs` |
| `XAmzTargetRunTask` | `src/AmazonEcs/Models/Enums/XAmzTargetRunTask.cs` |
| `RunTaskError` | `src/AmazonEcs/Errors/RunTaskError.cs` |

### StartTask

- **Auth**: `options.Sigv4`
- **Signature**: `StartTask(StartTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartTaskError>> StartTaskAsResult(StartTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartTaskOperationRequest` | `src/AmazonEcs/Requests/Tasks/StartTaskOperationRequest.cs` |
| `XAmzTargetStartTask` | `src/AmazonEcs/Models/Enums/XAmzTargetStartTask.cs` |
| `StartTaskError` | `src/AmazonEcs/Errors/StartTaskError.cs` |

### StopTask

- **Auth**: `options.Sigv4`
- **Signature**: `StopTask(StopTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopTaskError>> StopTaskAsResult(StopTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopTaskOperationRequest` | `src/AmazonEcs/Requests/Tasks/StopTaskOperationRequest.cs` |
| `XAmzTargetStopTask` | `src/AmazonEcs/Models/Enums/XAmzTargetStopTask.cs` |
| `StopTaskError` | `src/AmazonEcs/Errors/StopTaskError.cs` |

### TagResource4

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource4(TagResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResource4Error>> TagResource4AsResult(TagResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResource4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource4Request` | `src/AmazonEcs/Requests/Tasks/TagResource4Request.cs` |
| `XAmzTargetTagResource` | `src/AmazonEcs/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResource4Error` | `src/AmazonEcs/Errors/TagResource4Error.cs` |

### UntagResource4

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource4(UntagResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResource4Error>> UntagResource4AsResult(UntagResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResource4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource4Request` | `src/AmazonEcs/Requests/Tasks/UntagResource4Request.cs` |
| `XAmzTargetUntagResource` | `src/AmazonEcs/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResource4Error` | `src/AmazonEcs/Errors/UntagResource4Error.cs` |

