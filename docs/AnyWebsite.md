# Zernio.Model.AnyWebsite

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ProfileId** | **string** |  | 
**Url** | **string** | The website, such as &#x60;https://brand.com&#x60;. A bare domain also allows its &#x60;www.&#x60; host. | 
**AdAccounts** | [**List&lt;TrackingSiteAdAccountsInner&gt;**](TrackingSiteAdAccountsInner.md) | The ad accounts the new site sends its conversions to, named as &#x60;POST /v1/tracking-sites/ad-accounts/link&#x60; names them (from the ad accounts list). Each one is linked to this site only; each ad account and destination may appear once. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

