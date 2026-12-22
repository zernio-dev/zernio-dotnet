# Zernio.Model.CreatePaymentMethodSetupLinkRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MakeDefault** | **bool** | Make the new card the default one. False keeps the current default and saves the new card as a backup. | [optional] [default to true]
**SuccessUrl** | **string** | HTTPS URL where Stripe sends the person after saving a card. Defaults to the Zernio Billing page. Supports Stripe&#39;s &#x60;{CHECKOUT_SESSION_ID}&#x60; placeholder. | [optional] 
**CancelUrl** | **string** | HTTPS URL where Stripe sends the person if they cancel without saving a card. Defaults to the Zernio Billing page. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

