# Zernio.Model.GetAdSpendStatement200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Currency** | **string** |  | 
**From** | **DateTime** |  | 
**To** | **DateTime** |  | 
**FeeBps** | **int** | The Zernio fee on media spend, in basis points. Current managed ad spend has no platform fee. | 
**SpendCents** | **int** | Media spend charged in the period. | 
**FeeCents** | **int** | Zernio fee charged in the period. | 
**Accounts** | [**List&lt;GetAdSpendStatement200ResponseAccountsInner&gt;**](GetAdSpendStatement200ResponseAccountsInner.md) |  | 
**Businesses** | [**List&lt;GetAdSpendStatement200ResponseBusinessesInner&gt;**](GetAdSpendStatement200ResponseBusinessesInner.md) | The same charges added up per business (application): one balance pays for every business of the workspace. | 
**OwedCurrency** | **string** | Only with &#x60;currency: usd&#x60;. | [optional] 
**OwedCents** | **int** | Only with &#x60;currency: usd&#x60;: what the balance is below zero now. | [optional] 
**OwedExplanation** | **string** | Only with &#x60;currency: usd&#x60;: the sentence to show while something is owed. | [optional] 
**Pagination** | [**GetManagedAdsEnrollment200ResponsePagination**](GetManagedAdsEnrollment200ResponsePagination.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

