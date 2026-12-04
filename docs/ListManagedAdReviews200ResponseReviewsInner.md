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
**CreatedAt** | **DateTime** |  | 
**DecidedAt** | **DateTime?** |  | 
**PendingChange** | [**ListManagedAdReviews200ResponseReviewsInnerAllOfPendingChange**](ListManagedAdReviews200ResponseReviewsInnerAllOfPendingChange.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

