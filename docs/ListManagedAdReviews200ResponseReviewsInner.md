# Zernio.Model.ListManagedAdReviews200ResponseReviewsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AdId** | **string** |  | 
**Status** | **string** |  | 
**Reason** | **string** | Why the ad did not pass or was paused. | 
**Stage** | **string** | &#x60;checking&#x60; while the automatic check runs (seconds to minutes), &#x60;staff_review&#x60; while a person checks it, then the decision: &#x60;passed&#x60;, &#x60;not_passed&#x60; or &#x60;paused&#x60;. | 
**Message** | **string** | The sentence to show. | 
**ExpectedBy** | **DateTime** | When a person should have checked the ad. Only on &#x60;staff_review&#x60;. | 
**Name** | **string** | The ad&#39;s name. | 
**Platform** | **string** |  | 
**ManagedAdAccountId** | **string** |  | 
**PauseReason** | **string** | Set when a vehicle ad is paused for something you fix in Merchant Center: &#x60;merchant_link_gone&#x60;, &#x60;vehicle_store_changed&#x60;, &#x60;vehicle_store_unreadable&#x60; or &#x60;vehicle_store_empty&#x60;. Null for any other pause and stage. | [optional] 
**CanEdit** | **bool** | Whether customer edits to reviewed fields are allowed on this ad. | [optional] 
**CreatedAt** | **DateTime** |  | 
**DecidedAt** | **DateTime?** |  | 
**DisputedAt** | **DateTime?** | When the customer asked a person to review a rejection. Null otherwise. | [optional] 
**RequestedStatus** | **string** | What the create asked for: &#x60;active&#x60; switches the ad on when the Zernio check passes; &#x60;paused&#x60; (\&quot;Create as paused\&quot;) leaves it off. Null on older reviews. | [optional] 
**PendingChange** | [**ListManagedAdReviews200ResponseReviewsInnerAllOfPendingChange**](ListManagedAdReviews200ResponseReviewsInnerAllOfPendingChange.md) |  | 
**NetworkIssues** | [**List&lt;ListManagedAdReviews200ResponseReviewsInnerAllOfNetworkIssuesInner&gt;**](ListManagedAdReviews200ResponseReviewsInnerAllOfNetworkIssuesInner.md) | What Meta holds against an ad it did not refuse: why it does not show everywhere, or does not run. A problem outside the ad itself reads \&quot;We&#39;re looking into it\&quot;: Zernio is checking it. Empty when there is nothing, and on other networks. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

