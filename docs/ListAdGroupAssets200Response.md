# Zernio.Model.ListAdGroupAssets200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AdGroupId** | **string** |  | [optional] 
**Sitelinks** | [**List&lt;ListAdGroupAssets200ResponseSitelinksInner&gt;**](ListAdGroupAssets200ResponseSitelinksInner.md) |  | [optional] 
**Callouts** | [**List&lt;ListAdGroupAssets200ResponseCalloutsInner&gt;**](ListAdGroupAssets200ResponseCalloutsInner.md) |  | [optional] 
**StructuredSnippets** | [**List&lt;ListAdGroupAssets200ResponseStructuredSnippetsInner&gt;**](ListAdGroupAssets200ResponseStructuredSnippetsInner.md) |  | [optional] 
**CallAssets** | [**List&lt;ListAdGroupAssets200ResponseCallAssetsInner&gt;**](ListAdGroupAssets200ResponseCallAssetsInner.md) |  | [optional] 
**Images** | [**List&lt;ListAdGroupAssets200ResponseImagesInner&gt;**](ListAdGroupAssets200ResponseImagesInner.md) |  | [optional] 
**OtherAssets** | [**List&lt;ListAdGroupAssets200ResponseOtherAssetsInner&gt;**](ListAdGroupAssets200ResponseOtherAssetsInner.md) | Every other linked asset, such as ones Google added automatically. Detach one with DELETE using its adGroupAssetResourceName. | [optional] 
**CachedAt** | **DateTime?** | Time of the cached Google read. Null when no cache was used. | [optional] 
**Stale** | **bool** | True when exhausted quota required returning the last successful read. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

