# Zernio.Model.ListCampaignAssets200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CampaignId** | **string** |  | [optional] 
**Sitelinks** | [**List&lt;ListCampaignAssets200ResponseSitelinksInner&gt;**](ListCampaignAssets200ResponseSitelinksInner.md) |  | [optional] 
**Callouts** | [**List&lt;ListCampaignAssets200ResponseCalloutsInner&gt;**](ListCampaignAssets200ResponseCalloutsInner.md) |  | [optional] 
**StructuredSnippets** | [**List&lt;ListCampaignAssets200ResponseStructuredSnippetsInner&gt;**](ListCampaignAssets200ResponseStructuredSnippetsInner.md) |  | [optional] 
**CallAssets** | [**List&lt;ListCampaignAssets200ResponseCallAssetsInner&gt;**](ListCampaignAssets200ResponseCallAssetsInner.md) |  | [optional] 
**Images** | [**List&lt;ListCampaignAssets200ResponseImagesInner&gt;**](ListCampaignAssets200ResponseImagesInner.md) |  | [optional] 
**BusinessNames** | [**List&lt;ListCampaignAssets200ResponseBusinessNamesInner&gt;**](ListCampaignAssets200ResponseBusinessNamesInner.md) | The campaign&#39;s business name (Search), with its approval. Usually one. | [optional] 
**BusinessLogos** | [**List&lt;ListCampaignAssets200ResponseBusinessLogosInner&gt;**](ListCampaignAssets200ResponseBusinessLogosInner.md) | The campaign&#39;s business logo (Search), with its approval. Usually one. | [optional] 
**OtherAssets** | [**List&lt;ListCampaignAssets200ResponseOtherAssetsInner&gt;**](ListCampaignAssets200ResponseOtherAssetsInner.md) | Every other linked asset, such as logos or promotions Google added automatically. Detach one with DELETE using its campaignAssetResourceName. | [optional] 
**CachedAt** | **DateTime?** | Time of the cached Google read. Null when no cache was used. | [optional] 
**Stale** | **bool** | True when exhausted quota required returning the last successful read. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

