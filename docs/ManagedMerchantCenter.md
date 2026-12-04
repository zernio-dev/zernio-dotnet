# Zernio.Model.ManagedMerchantCenter
The Merchant Center Zernio set up for a Google ad account by Zernio.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MerchantId** | **string** |  | 
**WebsiteUrl** | **string** |  | 
**Status** | **string** | &#x60;verify_website&#x60; until the website carries the meta tag or the DNS record, &#x60;linking&#x60; while Zernio finishes the setup, &#x60;ready&#x60; once products can be advertised. | 
**Verification** | [**ManagedMerchantCenterVerification**](ManagedMerchantCenterVerification.md) |  | 
**FeedUrl** | **string** | Where Merchant Center reads the products. | 
**LastError** | **string** |  | 
**OneClick** | [**ManagedMerchantCenterOneClick**](ManagedMerchantCenterOneClick.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

