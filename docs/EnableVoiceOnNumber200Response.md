# Zernio.Model.EnableVoiceOnNumber200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Enabled** | **bool** |  | [optional] 
**PhoneNumber** | **string** |  | [optional] 
**PstnForwardTo** | **string** |  | [optional] 
**SipAuthUsername** | **string** | SIP digest auth username for a sip: forward destination, or null if not set. | [optional] 
**SipAuthPasswordConfigured** | **bool** | True when a SIP digest password is stored. The password itself is never returned. | [optional] 
**RingInBrowser** | **bool** |  | [optional] 
**RecordingEnabled** | **bool** |  | [optional] 
**TranscriptionEnabled** | **bool** |  | [optional] 
**TranscriptionLanguage** | **string** |  | [optional] 
**VoicemailEnabled** | **bool** |  | [optional] 
**VoicemailGreeting** | **string** |  | [optional] 
**BusinessHoursEnabled** | **bool** |  | [optional] 
**BusinessHoursTimezone** | **string** |  | [optional] 
**BusinessHours** | [**List&lt;EnableVoiceOnNumber200ResponseBusinessHoursInner&gt;**](EnableVoiceOnNumber200ResponseBusinessHoursInner.md) |  | [optional] 
**BlockedCallers** | **List&lt;string&gt;** |  | [optional] 
**ForwardCallerId** | **string** |  | [optional] 
**IvrEnabled** | **bool** |  | [optional] 
**IvrPrompt** | **string** |  | [optional] 
**IvrOptions** | [**List&lt;EnableVoiceOnNumber200ResponseIvrOptionsInner&gt;**](EnableVoiceOnNumber200ResponseIvrOptionsInner.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

