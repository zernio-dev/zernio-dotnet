# Zernio.Model.CommentAutomationSendCheckoutAction
Send a product checkout card DM using the connected store's untouched checkout URL. Mutually exclusive with buttons, template, and quickReplies.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**StoreAccountId** | **string** | Connected commerce store account ID (Shopify or WooCommerce) on the same profile. | 
**ProductId** | **string** | Product ID from the connected store. | 
**VariantId** | **string** | Optional variant ID. Defaults to the product&#39;s first available variant. | [optional] 
**Quantity** | **int** | Quantity to add to the checkout cart. | [optional] [default to 1]
**ButtonLabel** | **string** | Checkout button label on the DM card (max 20 characters, defaults to Checkout). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

