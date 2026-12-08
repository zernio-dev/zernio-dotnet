# Zernio.Model.UpdateCampaignTargetingRequestTargeting

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Devices** | [**List&lt;UpdateCampaignTargetingRequestTargetingDevicesInner&gt;**](UpdateCampaignTargetingRequestTargetingDevicesInner.md) | Devices to include. Devices not listed become excluded (negative) criteria, same contract as the existing devices-only edit. | [optional] 
**Locations** | [**UpdateCampaignTargetingRequestTargetingLocations**](UpdateCampaignTargetingRequestTargetingLocations.md) |  | [optional] 
**Languages** | **List&lt;string&gt;** | Google&#39;s language codes (ISO 639-1, plus variants such as &#x60;zh_CN&#x60;), e.g. [\&quot;en\&quot;, \&quot;de\&quot;]. | [optional] 
**ExcludedLocations** | [**UpdateCampaignTargetingRequestTargetingExcludedLocations**](UpdateCampaignTargetingRequestTargetingExcludedLocations.md) |  | [optional] 
**LocationTargetingType** | **GoogleLocationTargetingType** |  | [optional] 
**AudienceInclude** | **List&lt;string&gt;** | Google Ads user list ids the campaign includes. Replaces the included set; [] or null clears it. | [optional] 
**AudienceExclude** | **List&lt;string&gt;** | Google Ads user list ids the campaign excludes. Replaces the excluded set; [] or null clears it. | [optional] 
**AudienceMode** | **string** | How every included list on the campaign acts: observation (bid only) or targeting (restricts the campaign to its lists). Left out with included lists: the campaign keeps its mode, or gets observation when it has none. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

