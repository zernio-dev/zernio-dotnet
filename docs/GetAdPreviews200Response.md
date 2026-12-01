# Zernio.Model.GetAdPreviews200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AdId** | **string** |  | [optional] 
**Platform** | **string** | The ad&#39;s platform: facebook, instagram, linkedin, pinterest or twitter (X). | [optional] 
**Synced** | **bool** | False when the ad was read live from Meta because it is not in Zernio&#39;s store (request made with &#x60;accountId&#x60;). | [optional] 
**Previews** | [**List&lt;GetAdPreviews200ResponsePreviewsInner&gt;**](GetAdPreviews200ResponsePreviewsInner.md) | One entry per Meta format or LinkedIn placement, one entry on Pinterest and X. Empty when the ad has no Pin or post to preview. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

