# Zernio.Model.WebhookPayloadAccountAdsSyncFailedSync

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LastSuccessfulSyncAt** | **DateTime** |  | 
**FailureCount** | **int** | Consecutive failed sync attempts on the ad account&#39;s ads. | 
**ErrorCategory** | **string** | Why the ad account stopped syncing. New values may be added.  - &#x60;ad_account_not_listed&#x60;: the platform no longer returns the ad account to this connection (access removed, or a platform-side change). - &#x60;ad_account_inactive&#x60;: the platform still returns the ad account but reports it disabled, closed or restricted. Resolve it with the platform; a reconnect does not help. - &#x60;sync_error&#x60;: the platform returned an error, see &#x60;error&#x60;. - &#x60;stale&#x60;: no sync succeeded and no error was recorded.  | 
**Error** | **string** | Human-readable detail, for display and debugging. Branch on errorCategory. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

