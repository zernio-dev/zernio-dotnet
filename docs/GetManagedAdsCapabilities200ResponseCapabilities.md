# Zernio.Model.GetManagedAdsCapabilities200ResponseCapabilities

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**UnavailableSpecialAdCategories** | **List&lt;string&gt;** | Meta special ad categories refused (400) on an ad account by Zernio. | [optional] 
**UnavailableSpecialAdCategoriesMessage** | **string** |  | [optional] 
**UnavailableCountries** | [**List&lt;GetManagedAdsCapabilities200ResponseCapabilitiesUnavailableCountriesInner&gt;**](GetManagedAdsCapabilities200ResponseCapabilitiesUnavailableCountriesInner.md) |  | [optional] 
**UnavailableCountryGroups** | **List&lt;string&gt;** | Meta country groups that take in an unavailable country. | [optional] 
**UnavailableCountriesMessage** | **string** |  | [optional] 
**UnavailableCampaignTypes** | **List&lt;string&gt;** |  | [optional] 
**UnavailableCampaignTypesMessage** | **string** |  | [optional] 
**UnavailableMerchantCenter** | **bool** | True: use the Merchant Center Zernio sets up (&#x60;POST /v1/connect/googleads/zernio-managed/{managedAdAccountId}/merchant-center&#x60;), not your own. | [optional] 
**ReservedBuying** | [**GetManagedAdsCapabilities200ResponseCapabilitiesReservedBuying**](GetManagedAdsCapabilities200ResponseCapabilitiesReservedBuying.md) |  | [optional] 
**CheckedChanges** | **List&lt;string&gt;** | The kinds of ad changes the Zernio check reviews before they go live. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

