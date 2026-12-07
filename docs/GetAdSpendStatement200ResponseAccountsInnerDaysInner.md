# Zernio.Model.GetAdSpendStatement200ResponseAccountsInnerDaysInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Day** | **DateOnly** | The account&#39;s local day the charge is for. | 
**SpendCents** | **int** |  | 
**FeeCents** | **int** |  | 
**Final** | **bool** | True once the charge will not move; false while a true-up may still adjust it. | 
**HeldSpendCents** | **int** | Google: cost Google served that day above what it bills (past twice the daily budget, or the month&#39;s limit). Google covers it, so it is never charged to your balance. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

