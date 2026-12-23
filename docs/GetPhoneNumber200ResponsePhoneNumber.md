# Zernio.Model.GetPhoneNumber200ResponsePhoneNumber

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**PhoneNumber** | **string** |  | [optional] 
**Label** | **string** | Optional label set by the user to organize numbers (up to 64 characters). Absent when unset. | [optional] 
**Status** | **string** |  | [optional] 
**Country** | **string** |  | [optional] 
**MetaPreverifiedId** | **string** |  | [optional] 
**MetaVerificationStatus** | **string** |  | [optional] 
**OnfidoVerificationUrl** | **string** | For a regulated number with an Onfido ID step: the link to forward to the end user. Appears once the order is placed; null otherwise. | [optional] 
**EndUserFirstName** | **string** |  | [optional] 
**EndUserLastName** | **string** |  | [optional] 
**RegulatoryDeclineReason** | **string** | Reviewer rejection reason when status is regulatory_declined. | [optional] 
**ProvisionedAt** | **DateTime** |  | [optional] 
**SipTrunkId** | **string** | SIP trunk the number is attached to; null when not trunked. While attached, enabling Calls or WhatsApp calling, requesting WhatsApp verification, and releasing the number all return 409. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

