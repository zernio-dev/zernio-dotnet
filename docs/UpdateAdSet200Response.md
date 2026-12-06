# Zernio.Model.UpdateAdSet200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ValidateOnly** | **bool** | Present and true when the request was sent with validateOnly: nothing was changed. The other fields of a real update are then absent. | [optional] 
**Results** | [**List&lt;AdWriteValidationResult&gt;**](AdWriteValidationResult.md) | validateOnly only: one entry, the object Meta validated. | [optional] 
**Message** | **string** | validateOnly only: what was validated. | [optional] 
**Budget** | [**AdBudget**](AdBudget.md) |  | [optional] 
**BudgetLevel** | **string** |  | [optional] 
**Status** | **string** | As in PUT /v1/ads/ad-sets/{adSetId}/status: delivery derived from the switches read back. | [optional] 
**PlatformAdSetStatus** | **string** | The ad set&#39;s status read back from the platform, as in PUT /v1/ads/ad-sets/{adSetId}/status (Meta returns the ad set&#39;s effective_status, Reddit the ad group&#39;s configured_status); null when it could not be read. | [optional] 
**PlatformCampaignStatus** | **string** |  | [optional] 
**StatusReadAt** | **DateTime?** |  | [optional] 
**StatusUpdated** | **int** | 1 when the ad set&#39;s switch was written. | [optional] 
**StatusSkipped** | **int** | 1 when a live read showed it already in the requested state. | [optional] 
**StatusSkippedReasons** | **List&lt;string&gt;** |  | [optional] 
**BidStrategy** | **BidStrategy** |  | [optional] 
**BidAmount** | **decimal?** |  | [optional] 
**RoasAverageFloor** | **decimal?** |  | [optional] 
**PlatformSpecificData** | **Object** |  | [optional] 
**Targeting** | **Object** | Present when &#x60;placements&#x60; or &#x60;targeting&#x60; was sent. The ad set&#39;s full targeting as written, in the platform&#39;s own vocabulary (Meta or Reddit snake_case). Stored as the ad set&#39;s &#x60;targeting&#x60;.  - Meta stores the same object on its ads. - Reddit stores it on its ads in the create vocabulary (&#x60;countries&#x60;, &#x60;communities&#x60;, ...), as GET /v1/ads/ad-sets/{adSetId}/targeting returns it. | [optional] 
**StartDate** | **string** | Reddit: the start_time written, a UTC instant. Present when &#x60;startDate&#x60; was sent. | [optional] 
**EndDate** | **string** | Reddit: the end_time written, a UTC instant, or null when the end date was removed. Present when &#x60;endDate&#x60; was sent. | [optional] 
**Name** | **string** | The new ad set name. Present when &#x60;name&#x60; was sent. | [optional] 
**ValueRuleSetId** | **string** | Meta only. The value rule set attached. Present when &#x60;valueRuleSetId&#x60; was sent. | [optional] 
**ValueRulesApplied** | **bool** | Meta only. Whether value rules apply to the ad set. Present when &#x60;valueRulesApplied&#x60; was sent. | [optional] 
**SmartTargeting** | **Dictionary&lt;string, Object&gt;** | TikTok only. The smart targeting switches written. Present when &#x60;smartTargeting&#x60; was sent. | [optional] 
**Placements** | **Object** |  | [optional] 
**DsaBeneficiary** | **string** | Meta only. The beneficiary written. Present when &#x60;dsaBeneficiary&#x60; was sent. | [optional] 
**DsaPayor** | **string** | Meta only. The payor written. Present when &#x60;dsaPayor&#x60; was sent. | [optional] 
**RegionalRegulatedCategories** | **List&lt;string&gt;** | Meta only. The regional regulated categories written. Present when sent. | [optional] 
**RegionalRegulationIdentities** | **Dictionary&lt;string, string&gt;** | Meta only. The regional regulation identities written. Present when sent. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

