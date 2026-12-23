# Zernio.Model.CommerceMessageRefOneOf2

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** |  | 
**StoreAccountId** | **string** | Connected commerce store account ID (Shopify or WooCommerce). | 
**CartId** | **string** | Cart ID to convert into a checkout when checkoutUrl is not already provided. | [optional] 
**CheckoutId** | **string** | Optional checkout identifier from the store. | [optional] 
**CheckoutUrl** | **string** | Direct checkout or continue URL returned by the store. Sent verbatim, never rewritten or wrapped. | [optional] 
**Title** | **string** | Optional card headline (max 80 characters). | [optional] 
**Subtitle** | **string** | Optional card subtitle or total summary (max 80 characters). | [optional] 
**ImageUrl** | **string** | Optional product or checkout header image URL. | [optional] 
**CtaLabel** | **string** | Button label shown on the card (max 20 characters). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

