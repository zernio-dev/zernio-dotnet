# Zernio.Model.ListCampaignAssets200ResponseBusinessLogosInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PrimaryStatus** | **string** | Serving state of the campaign link (&#x60;campaign_asset.primary_status&#x60;): ELIGIBLE, LIMITED, NOT_ELIGIBLE, PENDING, PAUSED, REMOVED or UNKNOWN. | [optional] 
**PrimaryStatusReasons** | **List&lt;string&gt;** | Why it is not serving at full capacity (&#x60;campaign_asset.primary_status_reasons&#x60;): ASSET_UNDER_REVIEW, ASSET_DISAPPROVED, ASSET_APPROVED_LABELED, ASSET_LINK_PAUSED or ASSET_LINK_REMOVED. | [optional] 
**ApprovalStatus** | **string** | Policy approval of the asset (&#x60;asset.policy_summary.approval_status&#x60;): APPROVED, APPROVED_LIMITED, AREA_OF_INTEREST_ONLY, DISAPPROVED or UNKNOWN. | [optional] 
**ReviewStatus** | **string** | Policy review progress (&#x60;asset.policy_summary.review_status&#x60;): REVIEW_IN_PROGRESS, REVIEWED, UNDER_APPEAL, ELIGIBLE_MAY_SERVE or UNKNOWN. | [optional] 
**AssetResourceName** | **string** |  | [optional] 
**CampaignAssetResourceName** | **string** |  | [optional] 
**ImageUrl** | **string** | Google-hosted copy of the logo. | [optional] 
**Width** | **int** |  | [optional] 
**Height** | **int** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

