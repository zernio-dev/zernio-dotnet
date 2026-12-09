# Zernio.Model.AppleAdsPlatformData
Apple Ads options in platformSpecificData on POST /v1/ads/create. `appId` names the app of a new campaign and is refused with `existingCampaignId`, whose campaign keeps its own; the other fields set the new ad group.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AppId** | **string** | The App Store id of the app: the digits after &#x60;id&#x60; in its App Store URL. Required for a new campaign. | [optional] 
**DefaultBid** | **decimal** | The ad group&#39;s max cost per tap (CPT), in the ad account currency. | 
**SearchMatch** | **bool** | Lets Apple match the ad group to searches from the app&#39;s metadata. Off when omitted. | [optional] 
**Devices** | **List&lt;AppleAdsPlatformData.DevicesEnum&gt;** | The devices the ad group shows on. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

