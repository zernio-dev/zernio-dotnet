# Zernio.Model.CommerceMessageRefOneOf

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** |  | 
**StoreAccountId** | **string** | Connected commerce store account ID (Shopify or WooCommerce). | 
**ProductId** | **string** | Single product ID from the connected store. Mutually exclusive with productIds. | [optional] 
**ProductIds** | **List&lt;string&gt;** | Up to 10 product IDs for a WhatsApp product_list or carousel, or an Instagram/Facebook link-card carousel. Mutually exclusive with productId. | [optional] 
**VariantId** | **string** | Optional variant ID for single-product sends. Defaults to the first available variant. | [optional] 
**Quantity** | **int** | Quantity used when creating a checkout for a single product (defaults to 1). | [optional] 
**CreateCheckout** | **bool** | When true on a single-product send, creates a live cart and checkout and links directly to the untouched checkoutUrl. | [optional] 
**HeaderText** | **string** | WhatsApp product_list header text (max 60 characters). | [optional] 
**SectionTitle** | **string** | WhatsApp product_list section title (max 24 characters). | [optional] 
**CtaLabel** | **string** | Button label shown on the card (max 20 characters). | [optional] 
**CatalogId** | **string** | WhatsApp only: Meta Commerce Catalog ID linked to the WABA. When omitted, Zernio matches catalogs synced from the store and linked to the WABA. | [optional] 
**PreferNativeCatalog** | **bool** | WhatsApp only: when true, renders a native product or product_list message when a Meta catalog is linked; set false to always render a cta_url card. | [optional] [default to true]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

