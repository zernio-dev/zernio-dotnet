# Zernio.Model.CommerceMessageRef
Connected-store product, cart, or checkout reference. On WhatsApp renders a native product or product_list when a Meta catalog is linked, otherwise a cta_url interactive card (or media carousel). On Instagram and Facebook renders a DM link card with the untouched store or checkout URL.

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
**CartId** | **string** | Cart ID to convert into a checkout when checkoutUrl is not already provided. | 
**CheckoutId** | **string** | Optional checkout identifier from the store. | [optional] 
**CheckoutUrl** | **string** | Direct checkout or continue URL returned by the store. Sent verbatim, never rewritten or wrapped. | [optional] 
**Title** | **string** | Optional card headline (max 80 characters). | [optional] 
**Subtitle** | **string** | Optional card subtitle or total summary (max 80 characters). | [optional] 
**ImageUrl** | **string** | Optional product or checkout header image URL. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

