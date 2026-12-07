# Zernio.Model.ListTrackingSiteRecentHits200ResponseHitsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | The hit&#39;s event id. | 
**ReceivedAt** | **DateTime** |  | 
**EventName** | **string** | Such as &#x60;PageView&#x60;, &#x60;Purchase&#x60;, or a name the site pushed. | 
**PagePath** | **string** | The page&#39;s path, without its query. | 
**Pixels** | **List&lt;string&gt;** | The ad pixels that fired for this hit. | 
**AdStorage** | **bool** | Whether the visitor allowed ad storage. | 
**Bot** | **bool** | Whether the hit came from a bot. | 
**Unmapped** | **bool** | An event name the site sent that neither its &#x60;customEvents&#x60; nor the standard names match. It is recorded but not stored as a conversion or forwarded. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

