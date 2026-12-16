<!-- Generated file — do not edit; regenerated with the SDK. -->

# Clusters — operations

Accessor: `client.Clusters` · Source: `src/AmazonEcs/Api/Clusters.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCluster(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateClusterError>> CreateClusterAsResult(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterOperationRequest` | `src/AmazonEcs/Requests/Clusters/CreateClusterOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceClustersApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceClustersApi.cs` |
| `CreateClusterError` | `src/AmazonEcs/Errors/CreateClusterError.cs` |

### DeleteCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCluster(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteClusterError>> DeleteClusterAsResult(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterOperationRequest` | `src/AmazonEcs/Requests/Clusters/DeleteClusterOperationRequest.cs` |
| `XAmzTargetDeleteCluster` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteCluster.cs` |
| `DeleteClusterError` | `src/AmazonEcs/Errors/DeleteClusterError.cs` |

### DescribeClusters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClusters(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeClustersError>> DescribeClustersAsResult(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClustersOperationRequest` | `src/AmazonEcs/Requests/Clusters/DescribeClustersOperationRequest.cs` |
| `XAmzTargetDescribeClusters` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeClusters.cs` |
| `DescribeClustersError` | `src/AmazonEcs/Errors/DescribeClustersError.cs` |

### ListClusters

- **Auth**: `options.Sigv4`
- **Signature**: `ListClusters(ListClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListClustersError>> ListClustersAsResult(ListClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClustersOperationRequest` | `src/AmazonEcs/Requests/Clusters/ListClustersOperationRequest.cs` |
| `XAmzTargetListClusters` | `src/AmazonEcs/Models/Enums/XAmzTargetListClusters.cs` |
| `ListClustersError` | `src/AmazonEcs/Errors/ListClustersError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonEcs/Requests/Clusters/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonEcs/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonEcs/Errors/ListTagsForResourceError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonEcs/Requests/Clusters/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonEcs/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonEcs/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonEcs/Requests/Clusters/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonEcs/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonEcs/Errors/UntagResourceError.cs` |

### UpdateCluster

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCluster(UpdateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateClusterError>> UpdateClusterAsResult(UpdateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterOperationRequest` | `src/AmazonEcs/Requests/Clusters/UpdateClusterOperationRequest.cs` |
| `XAmzTargetUpdateCluster` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateCluster.cs` |
| `UpdateClusterError` | `src/AmazonEcs/Errors/UpdateClusterError.cs` |

