# Zernio.Model.ApiKeyRateLimitErrorDetails

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CurrentCount** | **int** | Requests counted in the current window. | 
**Limit** | **int** | Requests allowed in the window. | 
**RetryAfterSeconds** | **int** | The same value as &#x60;Retry-After&#x60;. | 
**Scope** | **string** | The route limit that was reached, when it is tighter than the key limit. | [optional] 
**Window** | **string** | That route limit&#39;s window, for example &#x60;1 m&#x60;. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

