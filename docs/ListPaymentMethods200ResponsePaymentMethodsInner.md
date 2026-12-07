# Zernio.Model.ListPaymentMethods200ResponsePaymentMethodsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | The payment method (&#x60;pm_...&#x60;). Pass it as &#x60;paymentMethodId&#x60; to &#x60;POST /v1/balance/top-ups&#x60;. | 
**Brand** | **string** | Card brand, for example &#x60;visa&#x60;. &#x60;link&#x60; for a Stripe Link wallet. | 
**Last4** | **string** |  | 
**ExpMonth** | **int?** |  | 
**ExpYear** | **int?** |  | 
**LinkEmail** | **string** | The email of a Stripe Link wallet. Absent or null for a card. | [optional] 
**IsDefault** | **bool** | The card charged when no &#x60;paymentMethodId&#x60; is given. | 
**PayerWallet** | **bool** | True for the card on the payer&#39;s own wallet that pays a workspace paid from it. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

