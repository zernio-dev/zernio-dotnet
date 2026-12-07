# Zernio.Model.CreatePaymentMethodSetupLink201Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Url** | **string** | Stripe&#39;s page where the person saves the card. | 
**SessionId** | **string** | The Stripe Checkout Session (&#x60;cs_...&#x60;). Read where it stands with &#x60;GET /v1/billing/payment-methods/setup-link/{sessionId}&#x60;. | 
**ExpiresAt** | **DateTime** | When the link stops working. | 
**MakeDefault** | **bool** | Whether the saved card will become the default card. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

