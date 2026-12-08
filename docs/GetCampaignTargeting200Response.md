# Zernio.Model.GetCampaignTargeting200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Devices** | [**List&lt;GetCampaignTargeting200ResponseDevicesInner&gt;**](GetCampaignTargeting200ResponseDevicesInner.md) |  | [optional] 
**Locations** | [**List&lt;GetCampaignTargeting200ResponseLocationsInner&gt;**](GetCampaignTargeting200ResponseLocationsInner.md) |  | [optional] 
**ExcludedLocations** | [**List&lt;GetCampaignTargeting200ResponseExcludedLocationsInner&gt;**](GetCampaignTargeting200ResponseExcludedLocationsInner.md) | The negative (excluded) location criteria, same item shape as &#x60;locations&#x60; with &#x60;negative: true&#x60;. | [optional] 
**ExcludedLocationsEditable** | **bool** | Whether PUT accepts &#x60;excludedLocations&#x60; for this campaign. False on Demand Gen, which returns 400 for any exclusion. | [optional] 
**Languages** | [**List&lt;GetCampaignTargeting200ResponseLanguagesInner&gt;**](GetCampaignTargeting200ResponseLanguagesInner.md) |  | [optional] 
**LocationTargetingType** | **string** | Who the location targeting reaches, see GoogleLocationTargetingType. Null when Google reports a legacy value (SEARCH_INTEREST) this API does not set. | [optional] 
**AudienceInclude** | **List&lt;string&gt;** | Google Ads user list ids the campaign includes (the value PUT &#x60;audienceInclude&#x60; replaces). | [optional] 
**AudienceExclude** | **List&lt;string&gt;** | Google Ads user list ids the campaign excludes (the value PUT &#x60;audienceExclude&#x60; replaces). | [optional] 
**AudienceMode** | **string** | How the included user lists act: observation (bid only, the campaign keeps its reach) or targeting (the campaign shows only to people on them). Null when the campaign has no audience setting. | [optional] 
**AudienceModeEditable** | **bool** | Whether PUT accepts &#x60;audienceMode&#x60; for this campaign. False on Performance Max, Demand Gen, App, Smart, Local, Local Services, Hotel and Travel campaigns, which have no audience setting. | [optional] 
**CachedAt** | **DateTime?** | When this targeting was fetched from Google. Null when it was never served from cache. | [optional] 
**Stale** | **bool** | True when Google&#39;s daily API quota was exhausted and this is the last successful fetch, not a live read. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

