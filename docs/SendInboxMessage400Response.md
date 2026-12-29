# Zernio.Model.SendInboxMessage400Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Error** | **string** |  | [optional] 
**Type** | **string** | Present on Meta and TikTok pass-through rejections: platform_error when the platform rejected the send (see platform/platformError below), invalid_request_error for validation failures. | [optional] 
**Code** | **string** | Stable machine-readable reason.  - PLATFORM_LIMITATION: a capability the platform does not offer (e.g. Bluesky and Reddit DMs reject media). - MISSING_PARTICIPANT: the stored conversation has no recipient to send to. - DIRECT_SEND_NOT_ELIGIBLE and DIRECT_SEND_BLOCKED: the WhatsApp Business Account needs Meta to grant or restore Direct Send access. - DIRECT_SEND_LIMITED: temporary; Meta lifts it on its own. - platform_api_error: the platform itself rejected the send (see platformError). - invalid_field_value: a field of the request is not valid (see param), such as a TikTok image whose attachmentUrl cannot be downloaded. Nothing was sent.  | [optional] 
**Param** | **string** | The request field at fault, when one is (e.g. attachmentUrl). | [optional] 
**Platform** | **string** | Present alongside code platform_api_error. The platform that rejected the send (e.g. instagram, facebook, whatsapp, tiktok). | [optional] 
**PlatformError** | [**SendInboxMessage400ResponsePlatformError**](SendInboxMessage400ResponsePlatformError.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

