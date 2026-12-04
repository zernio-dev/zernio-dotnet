# Zernio.Model.GetAdSpendStatement200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Currency** | **string** |  | 
**From** | **DateTime** |  | 
**To** | **DateTime** |  | 
**FeeBps** | **int** | The Zernio fee on media spend, in basis points. | 
**SpendCents** | **int** | Media spend charged in the period. | 
**FeeCents** | **int** | Zernio fee charged in the period. | 
**Accounts** | [**List&lt;GetAdSpendStatement200ResponseAccountsInner&gt;**](GetAdSpendStatement200ResponseAccountsInner.md) |  | 
**OwedCurrency** | **string** | Only with &#x60;currency: usd&#x60;. | [optional] 
**OwedCents** | **int** | Only with &#x60;currency: usd&#x60;: what the balance is below zero now. | [optional] 
**OwedExplanation** | **string** | Only with &#x60;currency: usd&#x60;: the sentence to show while something is owed. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

