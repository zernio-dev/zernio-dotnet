# Zernio.Model.AdKeywordListItem
A keyword as the listing returns it: an AdKeyword whose metrics also carry RevenueCat revenue, trials and paid subscriptions on Apple Ads bidding keywords.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Zernio keyword ID. Accepted as &#x60;keywordId&#x60; by PATCH/DELETE /v1/ads/keywords/{keywordId}. | [optional] 
**PlatformCriterionId** | **string** | Google ad_group_criterion.criterion_id. Unique only within its ad group (&#x60;adSetId&#x60;), not across the account. | [optional] 
**ResourceName** | **string** | Google resource name, customers/{adAccountId}/adGroupCriteria/{adSetId}~{platformCriterionId}. | [optional] 
**AccountId** | **string** | Account ID owning the sync | [optional] 
**ProfileId** | **string** | Profile the row belongs to: the profile of its owning connection (&#x60;accountId&#x60;); when that connection no longer exists, the requested profile (&#x60;profileId&#x60; filter) that reaches the row ad account, else the profile of the oldest connection of the row owner that reaches it. | [optional] 
**Platform** | **string** |  | [optional] 
**AdAccountId** | **string** | Google customer ID | [optional] 
**CampaignId** | **string** |  | [optional] 
**CampaignName** | **string** |  | [optional] 
**CampaignStatus** | **string** |  | [optional] 
**AdSetId** | **string** | Google ad group ID | [optional] 
**AdSetName** | **string** |  | [optional] 
**AdSetStatus** | **string** |  | [optional] 
**Keyword** | **string** |  | [optional] 
**MatchType** | **string** |  | [optional] 
**Status** | **string** |  | [optional] 
**Negative** | **bool** |  | [optional] 
**CpcBid** | **decimal** | Max CPC bid set on this keyword, in the ad account currency. Null when the keyword uses its ad group bid. Takes effect only under Manual CPC bidding. | [optional] 
**QualityScore** | **int** | Deprecated, use &#x60;quality.score&#x60;. Google Quality Score, 1-10. Null when unrated. | [optional] 
**Quality** | [**AdKeywordQuality**](AdKeywordQuality.md) |  | [optional] 
**SyncedAt** | **DateTime** | When Zernio last read this keyword from Google: the last successful keyword sync of its ad account, or a later edit through Zernio. | [optional] 
**Metrics** | [**AdKeywordListItemAllOfMetrics**](AdKeywordListItemAllOfMetrics.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

