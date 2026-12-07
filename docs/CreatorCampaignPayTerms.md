# Zernio.Model.CreatorCampaignPayTerms
Which changes to `economics` a `PATCH` takes now. Returned when a single campaign is read or written, not in lists. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**State** | **string** | &#x60;open&#x60;: any change. &#x60;increase_only&#x60;: a creator joined, so only changes that pay creators more. &#x60;locked&#x60;: none. | 
**Reason** | **string** | &#x60;joined&#x60; with &#x60;increase_only&#x60;. &#x60;started&#x60;, &#x60;earned&#x60; or &#x60;closed&#x60; with &#x60;locked&#x60;. Null while &#x60;open&#x60;. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

