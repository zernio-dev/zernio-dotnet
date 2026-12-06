# Zernio.Model.UpdateAdCampaign200Response
Echoes back only the fields you sent, plus `updated`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Updated** | **int** | Local Ad documents mirrored. 0 on the empty-campaign path. | [optional] 
**Name** | **string** | The new campaign name, when the request renamed it. | [optional] 
**Budget** | [**AdCampaignBudget**](AdCampaignBudget.md) |  | [optional] 
**BudgetLevel** | **string** |  | [optional] 
**BidStrategy** | **BidStrategy** |  | [optional] 
**BidAmount** | **decimal** |  | [optional] 
**RoasAverageFloor** | **decimal** |  | [optional] 
**PortfolioBidStrategyId** | **string** | Google only. Echoed back, but NOT mirrored onto local Ad documents (no column for it yet). | [optional] 
**TargetImpressionShare** | [**GoogleTargetImpressionShare**](GoogleTargetImpressionShare.md) |  | [optional] 
**ManualCpc** | [**GoogleManualCpc**](GoogleManualCpc.md) |  | [optional] 
**NetworkSettings** | [**GoogleNetworkSettings**](GoogleNetworkSettings.md) |  | [optional] 
**TrackingUrlTemplate** | **string** |  | [optional] 
**FinalUrlSuffix** | **string** |  | [optional] 
**SharedBudgetId** | **string** | Google only. Echoed back when the campaign moved budgets; &#x60;budget&#x60; is then the budget it now uses. | [optional] 
**PlatformSpecificData** | **Object** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

