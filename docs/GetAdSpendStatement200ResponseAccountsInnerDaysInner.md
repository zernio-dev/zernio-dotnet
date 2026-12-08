# Zernio.Model.GetAdSpendStatement200ResponseAccountsInnerDaysInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Day** | **DateOnly** | The account&#39;s local day the charge is for. | 
**SpendCents** | **int** |  | 
**FeeCents** | **int** |  | 
**Final** | **bool** | True once the charge will not move; false while a true-up may still adjust it. | 
**HeldSpendCents** | **int** | Google: spend Google served above what can be billed so far. Cost above 2x the daily budget is never charged; other excess may be charged later in the month. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

