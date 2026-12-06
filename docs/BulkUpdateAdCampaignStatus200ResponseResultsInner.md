# Zernio.Model.BulkUpdateAdCampaignStatus200ResponseResultsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PlatformCampaignId** | **string** |  | [optional] 
**Platform** | **string** |  | [optional] 
**Updated** | **int** |  | [optional] 
**Skipped** | **int** |  | [optional] 
**PlatformCampaignStatus** | **string** | The campaign&#39;s own switch read back from the platform; null when it could not be read. | [optional] 
**Error** | **string** |  | [optional] 
**ErrorCode** | **string** | Stable machine-readable reason for &#x60;error&#x60;, present on failed rows: &#x60;rate_limited&#x60; when the platform throttled the change, &#x60;not_found&#x60;, &#x60;reconnect_required&#x60;, &#x60;platform_api_error&#x60;, or &#x60;update_failed&#x60; when no finer code applies. New values may be added. | [optional] 
**RetryAfterSeconds** | **int** | Seconds to wait before resending this row. Present on throttled rows (&#x60;errorCode: rate_limited&#x60;) and other retryable failures. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

