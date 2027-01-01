# Zernio.Model.SelectInstagramAccount200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Message** | **string** |  | [optional] 
**RedirectUrl** | **string** | Redirect URL if a custom redirect_url was provided. On an ads connect it also carries &#x60;adsAccountId&#x60;, and &#x60;missing_permissions&#x60; (comma-separated) when the user left out a requested area. | [optional] 
**AdsAccountId** | **string** | Ads connect only (the redirect_url carries adsConnect&#x3D;true, as it does after GET /v1/connect/{platform}/ads). The metaads SocialAccount ID to use with the /v1/ads endpoints. &#x60;account.accountId&#x60; is the Instagram posting account. Absent when the ads account could not be created. | [optional] 
**Account** | [**SelectInstagramAccount200ResponseAccount**](SelectInstagramAccount200ResponseAccount.md) |  | [optional] 
**Accounts** | **List&lt;Object&gt;** | pageIds only. The connected accounts, same shape as &#x60;account&#x60;. The redirect_url then carries &#x60;accountIds&#x60; (comma-separated) and &#x60;accountId&#x60; of the first. | [optional] 
**Failed** | [**List&lt;SelectFacebookPage200ResponseFailedInner&gt;**](SelectFacebookPage200ResponseFailedInner.md) | pageIds only. The Pages whose Instagram account could not be connected while the others were. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

