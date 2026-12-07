# Zernio.Model.AdCampaign

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PlatformCampaignId** | **string** |  | [optional] 
**Platform** | **string** |  | [optional] 
**CampaignName** | **string** |  | [optional] 
**Status** | **AdStatus** | Delivery status derived from child ad statuses. Distinct from &#x60;reviewStatus&#x60;. | [optional] 
**ReviewStatus** | **AdReviewStatus** |  | [optional] 
**PlatformCampaignStatus** | **string** | Raw platform-level campaign status (Meta &#x60;effective_status&#x60;; ChatGPT (OpenAI): the campaign&#39;s own switch, active / paused / archived; TikTok: the campaign&#39;s own switch &#x60;operation_status&#x60;, ENABLE / DISABLE; Reddit: the campaign&#39;s &#x60;configured_status&#x60;, ACTIVE / PAUSED / ARCHIVED). | [optional] 
**StatusReadAt** | **DateTime?** | Only on GET /v1/ads/campaigns with &#x60;live&#x3D;true&#x60;. When &#x60;platformCampaignStatus&#x60; was read from the platform; null when this campaign could not be read live. | [optional] 
**NativeSettings** | **Dictionary&lt;string, Object&gt;** | TikTok only, only on GET /v1/ads/campaigns with &#x60;live&#x3D;true&#x60; and only on campaigns read live. A fixed subset of TikTok&#39;s campaign/get record, not the whole record, each field with TikTok&#39;s own value and present only when TikTok returns it:  - campaign_id, operation_status, objective_type - budget_mode (BUDGET_MODE_INFINITE means no campaign budget, so budget lives on the ad groups) - budget and budget_optimize_on  Plus advertiser_currency and advertiser_timezone from TikTok&#39;s advertiser/info. Whether the campaign is Upgraded Smart+ is &#x60;isSmartPlus&#x60;.  | [optional] 
**ConfigReadAt** | **DateTime?** | Only on GET /v1/ads/campaigns with &#x60;live&#x3D;true&#x60;. When &#x60;nativeSettings&#x60; was read from the platform. Null whenever native settings were not read now. | [optional] 
**CampaignIssuesInfo** | **List&lt;Object&gt;** | Platform-reported campaign issues (Meta &#x60;issues_info[]&#x60;). | [optional] 
**AdCount** | **int** |  | [optional] 
**Budget** | [**AdCampaignBudget**](AdCampaignBudget.md) |  | [optional] 
**CampaignBudget** | [**AdCampaignBudget**](AdCampaignBudget.md) |  | [optional] 
**BudgetLevel** | **string** | Canonical CBO/ABO indicator. See AdTreeCampaign.budgetLevel. | [optional] 
**IsBudgetScheduleEnabled** | **bool** | Meta-only. Mirrors Campaign.is_budget_schedule_enabled. | [optional] [default to false]
**Currency** | **string** | ISO 4217 currency code for all budget amounts. Budgets are NOT normalized to USD. | [optional] 
**Metrics** | [**AdMetrics**](AdMetrics.md) |  | [optional] 
**PlatformAdAccountId** | **string** |  | [optional] 
**PlatformAdAccountName** | **string** | Human-readable advertiser/account name from the platform. Refreshed on every sync. | [optional] 
**AccountId** | **string** |  | [optional] 
**ProfileId** | **string** | Profile the row belongs to: the profile of its owning connection (&#x60;accountId&#x60;); when that connection no longer exists, the requested profile (&#x60;profileId&#x60; filter) that reaches the row ad account, else the profile of the oldest connection of the row owner that reaches it. | [optional] 
**IsSmartPlus** | **bool** | TikTok only. true when the campaign is an Upgraded Smart+ campaign. See AdTreeCampaign.isSmartPlus. | [optional] 
**AdvertisingChannelType** | **string** | Google-only. Raw campaign.advertising_channel_type. See AdTreeCampaign.advertisingChannelType. | [optional] 
**PlatformObjective** | **string** | Raw Meta campaign objective (e.g. OUTCOME_SALES, OUTCOME_LEADS, OUTCOME_TRAFFIC) | [optional] 
**OptimizationGoal** | [**AdCampaignOptimizationGoal**](AdCampaignOptimizationGoal.md) |  | [optional] 
**BidStrategy** | **BidStrategy** |  | [optional] 
**BidAmount** | **decimal?** | Representative bid from the top-spending ad set (whole currency units). Meta: populated when bidStrategy is LOWEST_COST_WITH_BID_CAP or COST_CAP. LinkedIn: the campaign unitCost, ungated, where 0 is a real delivery-stopping value. | [optional] 
**RoasAverageFloor** | **decimal?** | Representative ROAS floor from the top-spending ad set. Decimal multiplier (2.0 &#x3D; 2.0x). | [optional] 
**PromotedObject** | [**AdTreeCampaignPromotedObject**](AdTreeCampaignPromotedObject.md) |  | [optional] 
**SpecialAdCategories** | **List&lt;string&gt;** | Meta only: the special ad categories the campaign declares, e.g. [\&quot;HOUSING\&quot;], as the sync last read them from Meta (for campaigns created anywhere), or from the ad that created it before the first sync. Absent when none is declared. | [optional] 
**Id** | **string** | Only on a campaign with no ads (&#x60;includeEmpty&#x60;): its &#x60;platformCampaignId&#x60;. | [optional] 
**Goal** | **string** | Only on a campaign with no ads (&#x60;includeEmpty&#x60;): the normalized goal of its Meta objective, when it maps to one. | [optional] 
**EarliestAd** | **DateTime?** | Creation time of the oldest ad in the campaign. On a campaign with no ads (&#x60;includeEmpty&#x60;), the campaign creation time on the platform, or null when the platform reports none. | [optional] 
**LatestAd** | **DateTime?** | Creation time of the newest ad in the campaign. On a campaign with no ads (&#x60;includeEmpty&#x60;), the campaign creation time on the platform, or null when the platform reports none. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

