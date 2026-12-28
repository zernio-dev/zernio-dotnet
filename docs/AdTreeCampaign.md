# Zernio.Model.AdTreeCampaign
Campaign with nested ad sets and rolled-up metrics

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Results** | **Dictionary&lt;string, decimal&gt;** | Only with &#x60;results&#x3D;true&#x60;. The values you sent for this campaign over the range, plus each formula they allow, by metric key. A metric with no value is absent. | [optional] 
**ResultStates** | **Dictionary&lt;string, AdTreeCampaign.InnerEnum&gt;** | Only with &#x60;results&#x3D;true&#x60;, on a Google campaign. Why a formula that reads Google Ads per-conversion-action values has no value in &#x60;results&#x60;, by metric key:  - &#x60;loading&#x60;: those values are still syncing for the range. They usually land within minutes of saving the formula. - &#x60;before_history&#x60;: the range starts more than 90 days ago, and those values are not stored for it.  | [optional] 
**PlatformCampaignId** | **string** |  | [optional] 
**Platform** | **string** |  | [optional] 
**CampaignName** | **string** |  | [optional] 
**CreatedTime** | **DateTime?** | Earliest &#x60;platformCreatedAt&#x60; across every ad in the campaign (platform ad creation time; falls back to &#x60;createdAt&#x60;, Zernio&#39;s sync time, for ads synced before that field existed).  Not the platform campaign&#39;s own creation time (Meta&#39;s &#x60;Campaign.created_time&#x60; etc. is not synced). A campaign created empty and populated later shows its first ad&#39;s time, not the campaign&#39;s.  Usable for sorting \&quot;most recently created\&quot; without the numeric-campaign-id heuristic. Same source as &#x60;AdTreeAdSet.createdTime&#x60; and &#x60;Ad.platformCreatedAt&#x60;; mirrors &#x60;AdCampaign.earliestAd&#x60;.  | [optional] 
**Status** | **AdStatus** | Delivery status derived from child ad statuses. Reads &#x60;paused&#x60; when the campaign is switched off on the platform (&#x60;platformCampaignStatus&#x60;), even while its ads still report their own switch as on. Distinct from &#x60;reviewStatus&#x60;, which reflects the platform-side review state. | [optional] 
**Schedule** | [**AdTreeCampaignSchedule**](AdTreeCampaignSchedule.md) |  | [optional] 
**ReviewStatus** | **AdReviewStatus** |  | [optional] 
**PlatformCampaignStatus** | **string** | Raw platform-level campaign status (Meta &#x60;effective_status&#x60;: ACTIVE, PAUSED, DELETED, ARCHIVED, IN_PROCESS, WITH_ISSUES; ChatGPT (OpenAI): the campaign&#39;s own switch, active / paused / archived, independent of the delivery &#x60;status&#x60;; TikTok: the campaign&#39;s own switch &#x60;operation_status&#x60;, ENABLE / DISABLE; Reddit: the campaign&#39;s &#x60;configured_status&#x60;, ACTIVE / PAUSED / ARCHIVED). Distinct from per-ad &#x60;platformStatus&#x60;. | [optional] 
**CampaignIssuesInfo** | **List&lt;Object&gt;** | Platform-reported campaign issues (Meta &#x60;issues_info[]&#x60;). Populated only when the platform has delivery issues to report; contains the specific error codes and messages. | [optional] 
**AdCount** | **int** | Total ads across all ad sets | [optional] 
**AdSetCount** | **int** |  | [optional] 
**Budget** | [**AdTreeCampaignBudget**](AdTreeCampaignBudget.md) |  | [optional] 
**CampaignBudget** | [**AdTreeCampaignCampaignBudget**](AdTreeCampaignCampaignBudget.md) |  | [optional] 
**BudgetLevel** | **string** | Canonical CBO/ABO indicator. &#x60;campaign&#x60; &#x3D; CBO (Advantage Campaign Budget, budget lives on the campaign). &#x60;adset&#x60; &#x3D; ABO (budget lives on each ad set). Route budget updates to the matching Meta entity. | [optional] 
**IsBudgetScheduleEnabled** | **bool** | Meta-only. Mirrors Campaign.is_budget_schedule_enabled: true when the campaign uses budget scheduling (time-based budget changes). Independent of CBO/ABO. | [optional] [default to false]
**Currency** | **string** | ISO 4217 currency code (e.g. USD, EUR, CLP, JPY) for all budget amounts in this campaign node. Budgets are NOT normalized to USD. | [optional] 
**Metrics** | [**AdMetrics**](AdMetrics.md) |  | [optional] 
**PreviousMetrics** | [**AdMetrics**](AdMetrics.md) | Only with &#x60;compare&#x3D;previous&#x60;. The same metrics over &#x60;previousRange&#x60;. | [optional] 
**PlatformAdAccountId** | **string** |  | [optional] 
**PlatformAdAccountName** | **string** | Human-readable advertiser/account name from the platform. Refreshed on every sync. | [optional] 
**AccountId** | **string** |  | [optional] 
**ProfileId** | **string** | Profile the row belongs to: the profile of its owning connection (&#x60;accountId&#x60;); when that connection no longer exists, the requested profile (&#x60;profileId&#x60; filter) that reaches the row ad account, else the profile of the oldest connection of the row owner that reaches it. | [optional] 
**IsSmartPlus** | **bool** | TikTok only. true when the campaign is an Upgraded Smart+ campaign (TikTok lists it on /smart_plus/campaign/get/), false when it is not.  Set by ads sync, so the key is absent on other platforms and on TikTok campaigns not synced since this field shipped.  On Smart+ objects Zernio can pause, resume, rename, delete and change the budget of the campaign and ad set, and pause, resume or rename an ad.  The ad set&#39;s targeting and bid amount and the ad&#39;s text and video can change too. Other edits answer 422 and belong in TikTok Ads Manager. | [optional] 
**AdvertisingChannelType** | **string** | Google-only. Raw campaign.advertising_channel_type (SEARCH, PERFORMANCE_MAX, LOCAL_SERVICES, VIDEO, DEMAND_GEN, DISPLAY, SHOPPING, ...). Serving surface, distinct from platformObjective (advertiser intent). Null/absent for non-Google platforms. | [optional] 
**PlatformObjective** | **string** | Raw Meta campaign objective (e.g. OUTCOME_SALES, OUTCOME_LEADS, OUTCOME_TRAFFIC) | [optional] 
**OptimizationGoal** | [**AdTreeCampaignOptimizationGoal**](AdTreeCampaignOptimizationGoal.md) |  | [optional] 
**BidStrategy** | **BidStrategy** |  | [optional] 
**BidAmount** | **decimal?** | Representative bid for the campaign, bubbled up from the top-spending ad set (whole currency units). Meta: populated when the ad-set bidStrategy is LOWEST_COST_WITH_BID_CAP or COST_CAP. LinkedIn: the campaign unitCost, which has no bidStrategy gate and where 0 is a real, delivery-stopping value rather than unset. | [optional] 
**RoasAverageFloor** | **decimal?** | Representative ROAS floor for the campaign, bubbled up from the top-spending ad set. Decimal multiplier (2.0 &#x3D; 2.0x). | [optional] 
**PromotedObject** | [**AdTreeCampaignPromotedObject**](AdTreeCampaignPromotedObject.md) |  | [optional] 
**SpecialAdCategories** | **List&lt;string&gt;** | Meta only: the special ad categories the campaign declares, e.g. [\&quot;HOUSING\&quot;], as the sync last read them from Meta (for campaigns created anywhere), or from the ad that created it before the first sync. Absent when none is declared. | [optional] 
**AdSets** | [**List&lt;AdTreeAdSet&gt;**](AdTreeAdSet.md) |  | [optional] 
**Daily** | [**List&lt;AdDailyMetrics&gt;**](AdDailyMetrics.md) | Per-day metric series for this campaign. Present only when &#x60;GET /v1/ads/tree&#x60; is called with &#x60;timeIncrement&#x3D;1&#x60; (any &#x60;dailyLevel&#x60;). This is the per-campaign daily trend. Summing its additive fields reproduces the campaign &#x60;metrics&#x60; total, except &#x60;reach&#x60;: on Meta the range total is de-duplicated, so daily reach does not sum to it. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

