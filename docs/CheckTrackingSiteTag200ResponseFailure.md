# Zernio.Model.CheckTrackingSiteTag200ResponseFailure
Why the page did not load. Null unless `result` is `unreachable`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Reason** | **string** | &#x60;status&#x60;: the page answered with an error status. &#x60;timeout&#x60;: no answer within 8 seconds. &#x60;off-site-redirect&#x60;: the page redirects to another domain. &#x60;unreachable&#x60;: no answer at all. | 
**Status** | **int?** | The HTTP status for &#x60;status&#x60;. | 
**RedirectHost** | **string** | The host the page redirects to for &#x60;off-site-redirect&#x60;. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

