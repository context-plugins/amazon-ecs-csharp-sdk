<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskDefinitions — operations

Accessor: `client.TaskDefinitions` · Source: `src/AmazonEcs/Api/TaskDefinitions.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteTaskDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTaskDefinitions(DeleteTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteTaskDefinitionsError>> DeleteTaskDefinitionsAsResult(DeleteTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTaskDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTaskDefinitionsOperationRequest` | `src/AmazonEcs/Requests/TaskDefinitions/DeleteTaskDefinitionsOperationRequest.cs` |
| `XAmzTargetDeleteTaskDefinitions` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteTaskDefinitions.cs` |
| `DeleteTaskDefinitionsError` | `src/AmazonEcs/Errors/DeleteTaskDefinitionsError.cs` |

### DeregisterTaskDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterTaskDefinition(DeregisterTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeregisterTaskDefinitionError>> DeregisterTaskDefinitionAsResult(DeregisterTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterTaskDefinitionOperationRequest` | `src/AmazonEcs/Requests/TaskDefinitions/DeregisterTaskDefinitionOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi.cs` |
| `DeregisterTaskDefinitionError` | `src/AmazonEcs/Errors/DeregisterTaskDefinitionError.cs` |

### DescribeTaskDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTaskDefinition(DescribeTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTaskDefinitionError>> DescribeTaskDefinitionAsResult(DescribeTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTaskDefinitionOperationRequest` | `src/AmazonEcs/Requests/TaskDefinitions/DescribeTaskDefinitionOperationRequest.cs` |
| `XAmzTargetDescribeTaskDefinition` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeTaskDefinition.cs` |
| `DescribeTaskDefinitionError` | `src/AmazonEcs/Errors/DescribeTaskDefinitionError.cs` |

### ListTagsForResource3

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource3(ListTagsForResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResource3Error>> ListTagsForResource3AsResult(ListTagsForResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource3Request` | `src/AmazonEcs/Requests/TaskDefinitions/ListTagsForResource3Request.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonEcs/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResource3Error` | `src/AmazonEcs/Errors/ListTagsForResource3Error.cs` |

### ListTaskDefinitionFamilies2

- **Auth**: `options.Sigv4`
- **Signature**: `ListTaskDefinitionFamilies2(ListTaskDefinitionFamilies2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTaskDefinitionFamilies2Error>> ListTaskDefinitionFamilies2AsResult(ListTaskDefinitionFamilies2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTaskDefinitionFamilies2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTaskDefinitionFamilies2Request` | `src/AmazonEcs/Requests/TaskDefinitions/ListTaskDefinitionFamilies2Request.cs` |
| `XAmzTargetListTaskDefinitionFamilies` | `src/AmazonEcs/Models/Enums/XAmzTargetListTaskDefinitionFamilies.cs` |
| `ListTaskDefinitionFamilies2Error` | `src/AmazonEcs/Errors/ListTaskDefinitionFamilies2Error.cs` |

### ListTaskDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListTaskDefinitions(ListTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTaskDefinitionsError>> ListTaskDefinitionsAsResult(ListTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTaskDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTaskDefinitionsOperationRequest` | `src/AmazonEcs/Requests/TaskDefinitions/ListTaskDefinitionsOperationRequest.cs` |
| `XAmzTargetListTaskDefinitions` | `src/AmazonEcs/Models/Enums/XAmzTargetListTaskDefinitions.cs` |
| `ListTaskDefinitionsError` | `src/AmazonEcs/Errors/ListTaskDefinitionsError.cs` |

### RegisterTaskDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterTaskDefinition(RegisterTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RegisterTaskDefinitionError>> RegisterTaskDefinitionAsResult(RegisterTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterTaskDefinitionOperationRequest` | `src/AmazonEcs/Requests/TaskDefinitions/RegisterTaskDefinitionOperationRequest.cs` |
| `XAmzTargetRegisterTaskDefinition` | `src/AmazonEcs/Models/Enums/XAmzTargetRegisterTaskDefinition.cs` |
| `RegisterTaskDefinitionError` | `src/AmazonEcs/Errors/RegisterTaskDefinitionError.cs` |

### TagResource3

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource3(TagResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResource3Error>> TagResource3AsResult(TagResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResource3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource3Request` | `src/AmazonEcs/Requests/TaskDefinitions/TagResource3Request.cs` |
| `XAmzTargetTagResource` | `src/AmazonEcs/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResource3Error` | `src/AmazonEcs/Errors/TagResource3Error.cs` |

### UntagResource3

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource3(UntagResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResource3Error>> UntagResource3AsResult(UntagResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResource3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource3Request` | `src/AmazonEcs/Requests/TaskDefinitions/UntagResource3Request.cs` |
| `XAmzTargetUntagResource` | `src/AmazonEcs/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResource3Error` | `src/AmazonEcs/Errors/UntagResource3Error.cs` |

