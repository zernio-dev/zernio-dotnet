# Zernio.Model.CreateTrackingSiteRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ProfileId** | **string** |  | 
**StoreAccountId** | **string** | A Shopify, WordPress, Wix, Webflow or Google Tag Manager account connected to the profile. | 
**Url** | **string** | The website, such as &#x60;https://brand.com&#x60;. A bare domain also allows its &#x60;www.&#x60; host. | 
**TagManagerContainer** | **string** | With a Google Tag Manager connection (required there, refused with any other store): the container the tag is published in, as &#x60;accounts/{accountId}/containers/{containerId}&#x60; (&#x60;path&#x60; from the containers list). | [optional] 
**AdAccounts** | [**List&lt;TrackingSiteAdAccountsInner&gt;**](TrackingSiteAdAccountsInner.md) | The ad accounts the new site sends its conversions to, named as &#x60;POST /v1/tracking-sites/ad-accounts/link&#x60; names them (from the ad accounts list). Each one is linked to this site only; each ad account and destination may appear once. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

