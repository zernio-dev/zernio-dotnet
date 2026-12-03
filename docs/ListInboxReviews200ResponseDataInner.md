# Zernio.Model.ListInboxReviews200ResponseDataInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Review identifier. For Google Business Profile this is the full review resource name (accounts/{accountId}/locations/{locationId}/reviews/{reviewId}), so it also encodes the location. | [optional] 
**Platform** | **string** |  | [optional] 
**AccountId** | **string** |  | [optional] 
**AccountUsername** | **string** |  | [optional] 
**LocationId** | **string** | Bare Google Business Profile location id the review belongs to. Google Business Profile only; absent for other platforms. | [optional] 
**LocationName** | **string** | Human-readable Google Business Profile location display name. Google Business Profile only; absent for other platforms. | [optional] 
**Reviewer** | [**ListInboxReviews200ResponseDataInnerReviewer**](ListInboxReviews200ResponseDataInnerReviewer.md) |  | [optional] 
**Rating** | **int?** | Star rating the reviewer gave, 1 to 5. Null for a Facebook recommendation without stars (see recommendationType). | [optional] 
**RecommendationType** | **string** | Facebook recommendation: positive means recommends, negative means does not recommend. Null or absent when unavailable; absent for other platforms. Independent of the numeric rating. | [optional] 
**Text** | **string** |  | [optional] 
**Created** | **DateTime** |  | [optional] 
**HasReply** | **bool** |  | [optional] 
**HasPhotos** | **bool** | Whether the review has at least one photo. Google Business Profile only; always false for other platforms. | [optional] 
**PhotoCount** | **int** | Number of photos attached to the review (photos only; videos are not counted). Google Business Profile only; 0 for other platforms. | [optional] 
**Photos** | [**List&lt;ListInboxReviews200ResponseDataInnerPhotosInner&gt;**](ListInboxReviews200ResponseDataInnerPhotosInner.md) | Photos attached to the review. Google Business Profile only; always an empty array for other platforms. | [optional] 
**Reply** | [**ListInboxReviews200ResponseDataInnerReply**](ListInboxReviews200ResponseDataInnerReply.md) |  | [optional] 
**Replies** | [**List&lt;ListInboxReviews200ResponseDataInnerRepliesInner&gt;**](ListInboxReviews200ResponseDataInnerRepliesInner.md) | Facebook only: every comment on the review, the Page&#39;s own replies and the reviewer&#39;s answers alike, in thread order (each top-level comment, oldest first, followed by its answers).  Up to 25 top-level comments and 25 answers to each. reply is the first top-level comment of the Page. Absent on Google Business Profile, which keeps a single reply. | [optional] 
**ReviewUrl** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

