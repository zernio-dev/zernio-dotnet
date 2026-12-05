# Zernio.Model.GetEventsOverview200ResponsePlatformsInnerDroppedToday
Today's events the destination did not get, by reason.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ConsentDenied** | **int** | The visitor denied a consent signal the platform needs. | [optional] 
**ConsentMissing** | **int** | A visitor in the EEA, UK or CH with no consent given. | [optional] 
**ClickExpired** | **int** | Google: the ad click is older than the conversion action&#39;s click-through window. | [optional] 
**BraidOnePerClick** | **int** | Google: a gbraid or wbraid was the only click id, and the action counts one conversion per click, which takes neither. | [optional] 
**Invalid** | **int** | Refused before sending as invalid (also counted in &#x60;failedToday&#x60;). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

