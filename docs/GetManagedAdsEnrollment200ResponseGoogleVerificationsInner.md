# Zernio.Model.GetManagedAdsEnrollment200ResponseGoogleVerificationsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ManagedAdAccountId** | **string** |  | 
**Name** | **string** |  | 
**PlatformAdAccountId** | **string** | The Google Ads customer id. | 
**Display** | **string** | &#x60;handled&#x60;: Zernio completes the verification, nothing for you to do. &#x60;documents_needed&#x60;: upload what &#x60;needs&#x60; lists. | 
**Verified** | **bool** | With &#x60;handled&#x60;: whether Google verified the advertiser. | [optional] 
**Needs** | **List&lt;GetManagedAdsEnrollment200ResponseGoogleVerificationsInner.NeedsEnum&gt;** | With &#x60;documents_needed&#x60;: the documents still missing. | [optional] 
**Deadline** | **DateTime?** | With &#x60;documents_needed&#x60;: Google&#39;s deadline. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

