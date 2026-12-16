<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccountSetting — operations

Accessor: `client.AccountSetting` · Source: `src/AmazonEcs/Api/AccountSetting.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAccountSetting

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccountSetting(DeleteAccountSettingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAccountSettingError>> DeleteAccountSettingAsResult(DeleteAccountSettingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccountSettingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccountSettingOperationRequest` | `src/AmazonEcs/Requests/AccountSetting/DeleteAccountSettingOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonEcs/Models/Enums/XAmzTarget.cs` |
| `DeleteAccountSettingError` | `src/AmazonEcs/Errors/DeleteAccountSettingError.cs` |

### ListAccountSettings

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountSettings(ListAccountSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAccountSettingsError>> ListAccountSettingsAsResult(ListAccountSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccountSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountSettingsOperationRequest` | `src/AmazonEcs/Requests/AccountSetting/ListAccountSettingsOperationRequest.cs` |
| `XAmzTargetListAccountSettings` | `src/AmazonEcs/Models/Enums/XAmzTargetListAccountSettings.cs` |
| `ListAccountSettingsError` | `src/AmazonEcs/Errors/ListAccountSettingsError.cs` |

### PutAccountSetting

- **Auth**: `options.Sigv4`
- **Signature**: `PutAccountSetting(PutAccountSettingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAccountSettingError>> PutAccountSettingAsResult(PutAccountSettingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAccountSettingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccountSettingOperationRequest` | `src/AmazonEcs/Requests/AccountSetting/PutAccountSettingOperationRequest.cs` |
| `XAmzTargetPutAccountSetting` | `src/AmazonEcs/Models/Enums/XAmzTargetPutAccountSetting.cs` |
| `PutAccountSettingError` | `src/AmazonEcs/Errors/PutAccountSettingError.cs` |

