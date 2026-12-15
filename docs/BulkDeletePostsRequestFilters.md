# Zernio.Model.BulkDeletePostsRequestFilters
Delete the posts that match, as `GET /v1/posts` filters them.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Status** | **string** | A post status, such as &#x60;draft&#x60;, &#x60;scheduled&#x60; or &#x60;failed&#x60;, or a comma-separated list of them. | [optional] 
**Platform** | **string** |  | [optional] 
**ProfileId** | **string** | A profile id, or a comma-separated list of them. | [optional] 
**CreatedBy** | **string** | The user ID that created the posts. | [optional] 
**DateFrom** | **string** | Scheduled on or after this date (&#x60;YYYY-MM-DD&#x60; or ISO 8601). | [optional] 
**DateTo** | **string** | Scheduled on or before this date (&#x60;YYYY-MM-DD&#x60; or ISO 8601). | [optional] 
**Timezone** | **string** | IANA timezone for &#x60;dateFrom&#x60; and &#x60;dateTo&#x60;. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

