# Zernio.Model.AdFieldsPostId
Boosted Zernio posts only. The post id; on GET /v1/ads/{adId} the post itself (`_id`, `content`, `mediaItems`), or null when that post no longer exists.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**MediaItems** | **List&lt;Object&gt;** |  | [optional] 
**Content** | **string** | null when the post content is no longer retained (&#x60;contentNotRetained&#x60;). | [optional] 
**ContentNotRetained** | **bool** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

