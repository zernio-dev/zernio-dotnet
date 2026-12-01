# Zernio.Model.CreatePost200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DryRun** | **bool** | Always true on this response | 
**CanPublish** | **bool** | True only when every evaluated TikTok account can publish now | 
**Tiktok** | [**List&lt;TikTokDryRunVerdictTiktokInner&gt;**](TikTokDryRunVerdictTiktokInner.md) | One verdict per &#x60;tiktok&#x60; entry in the request, in request order | 
**Message** | **string** |  | [optional] 
**Post** | [**Post**](Post.md) |  | [optional] 
**Warnings** | **List&lt;string&gt;** | Advisory notices about a post that was still created: truncated media, a recycling caveat, a field outside platforms[].platformSpecificData, or another platform&#39;s name for an option (e.g. &#x60;madeWithAi&#x60; on Instagram, which reads &#x60;isAiGenerated&#x60;). Absent when there are none. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

