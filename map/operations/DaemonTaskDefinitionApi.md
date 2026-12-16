<!-- Generated file — do not edit; regenerated with the SDK. -->

# DaemonTaskDefinitionApi — operations

Accessor: `client.DaemonTaskDefinitionApi` · Source: `src/AmazonEcs/Api/DaemonTaskDefinitionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDaemonTaskDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDaemonTaskDefinition(DeleteDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDaemonTaskDefinitionError>> DeleteDaemonTaskDefinitionAsResult(DeleteDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDaemonTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDaemonTaskDefinitionOperationRequest` | `src/AmazonEcs/Requests/DaemonTaskDefinitionApi/DeleteDaemonTaskDefinitionOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi.cs` |
| `DeleteDaemonTaskDefinitionError` | `src/AmazonEcs/Errors/DeleteDaemonTaskDefinitionError.cs` |

### DescribeDaemonTaskDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDaemonTaskDefinition(DescribeDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDaemonTaskDefinitionError>> DescribeDaemonTaskDefinitionAsResult(DescribeDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDaemonTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDaemonTaskDefinitionOperationRequest` | `src/AmazonEcs/Requests/DaemonTaskDefinitionApi/DescribeDaemonTaskDefinitionOperationRequest.cs` |
| `XAmzTargetDescribeDaemonTaskDefinition` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeDaemonTaskDefinition.cs` |
| `DescribeDaemonTaskDefinitionError` | `src/AmazonEcs/Errors/DescribeDaemonTaskDefinitionError.cs` |

### ListDaemonTaskDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListDaemonTaskDefinitions(ListDaemonTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDaemonTaskDefinitionsError>> ListDaemonTaskDefinitionsAsResult(ListDaemonTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDaemonTaskDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDaemonTaskDefinitionsOperationRequest` | `src/AmazonEcs/Requests/DaemonTaskDefinitionApi/ListDaemonTaskDefinitionsOperationRequest.cs` |
| `XAmzTargetListDaemonTaskDefinitions` | `src/AmazonEcs/Models/Enums/XAmzTargetListDaemonTaskDefinitions.cs` |
| `ListDaemonTaskDefinitionsError` | `src/AmazonEcs/Errors/ListDaemonTaskDefinitionsError.cs` |

### RegisterDaemonTaskDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterDaemonTaskDefinition(RegisterDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RegisterDaemonTaskDefinitionError>> RegisterDaemonTaskDefinitionAsResult(RegisterDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterDaemonTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterDaemonTaskDefinitionOperationRequest` | `src/AmazonEcs/Requests/DaemonTaskDefinitionApi/RegisterDaemonTaskDefinitionOperationRequest.cs` |
| `XAmzTargetRegisterDaemonTaskDefinition` | `src/AmazonEcs/Models/Enums/XAmzTargetRegisterDaemonTaskDefinition.cs` |
| `RegisterDaemonTaskDefinitionError` | `src/AmazonEcs/Errors/RegisterDaemonTaskDefinitionError.cs` |

