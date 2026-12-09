# Zernio.Model.ReviewWebhookReview
Review data shared by review.new, review.updated and review.restored payloads.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Platform review ID (e.g. \&quot;accounts/123/locations/456/reviews/789\&quot; for Google Business Profile). | 
**Platform** | **string** | Platform the review originated on (Google Business Profile or Facebook Pages). | 
**Rating** | **int?** | Star rating the reviewer gave. Null for a Facebook recommendation without stars. | 
**RecommendationType** | **string** | Facebook only. Whether the reviewer recommended the Page. | [optional] 
**Text** | **string** | Review text content. May be empty if the reviewer left only a rating. | 
**Reviewer** | [**ReviewWebhookReviewReviewer**](ReviewWebhookReviewReviewer.md) |  | 
**CreatedAt** | **DateTime** |  | 
**HasReply** | **bool** | Whether the connected account has replied to this review. | 
**Reply** | [**ReviewWebhookReviewReply**](ReviewWebhookReviewReply.md) |  | [optional] 
**Replies** | [**List&lt;ReviewWebhookReviewRepliesInner&gt;**](ReviewWebhookReviewRepliesInner.md) | Facebook only: every comment on the review, the Page&#39;s own replies and the reviewer&#39;s answers alike, in thread order (each top-level comment, oldest first, followed by its answers).  Up to 25 top-level comments and 25 answers to each. reply is the first top-level comment of the Page. Empty on review.new. Absent on Google Business Profile. | [optional] 
**ReviewUrl** | **string** | Same link as reviewUrl in GET /v1/inbox/reviews. Facebook: the review itself. Google Business Profile: a Google Maps search for the location&#39;s name, the same for every review of the location, because Google gives no link to one review. Absent when Google Business Profile has no location name. | [optional] 
**Photos** | [**List&lt;ReviewWebhookReviewPhotosInner&gt;**](ReviewWebhookReviewPhotosInner.md) | Google Business Profile only, absent on Facebook. Photos the reviewer attached (videos are left out), the same list as photos in GET /v1/inbox/reviews. Empty when there are none. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

