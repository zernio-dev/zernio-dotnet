# Zernio.Model.GetLinkedInPostAnalytics200ResponseAnalytics

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Impressions** | **int** | Times the post was shown | [optional] 
**Reach** | **int** | Unique members who saw the post | [optional] 
**Likes** | **int** | Reactions on the post | [optional] 
**Comments** | **int** | Comments on the post | [optional] 
**Shares** | **int** | Reshares of the post | [optional] 
**Saves** | **int** | Times the post was saved (personal accounts only; 0 for organization accounts) | [optional] 
**Sends** | **int** | Times the post was sent via LinkedIn messaging (personal accounts only; 0 for organization accounts) | [optional] 
**Clicks** | **int** | Organization accounts: all clicks on the post (LinkedIn clickCount). Personal accounts: clicks on links in the post. | [optional] 
**ProfileViews** | **int** | Profile views that came from the post (personal accounts only; 0 for organization accounts) | [optional] 
**Follows** | **int** | Follows gained from the post (personal accounts only; 0 for organization accounts) | [optional] 
**PremiumCtaClicks** | **int** | Clicks on the author&#39;s LinkedIn Premium custom button from this post (personal accounts only; 0 for organization accounts) | [optional] 
**Views** | **int** | Video views (video posts only) | [optional] 
**EngagementRate** | **decimal** | Engagement rate, as a percentage rounded to 2 decimals: (likes + comments + shares + clicks + saves + sends) / impressions * 100.  Unlike PostAnalytics.engagementRate on GET /v1/analytics, this one DOES count clicks and has no fallback denominator, so it is 0 whenever impressions is 0.  For organization accounts the value is the rate LinkedIn returns, not one computed here. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

