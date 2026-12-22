# Zernio.Model.ListSipTrunks200ResponseTrunksInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**Label** | **string** |  | [optional] 
**SipHost** | **string** |  | [optional] 
**SipPort** | **int** |  | [optional] 
**Transport** | **string** |  | [optional] 
**Termination** | [**ListSipTrunks200ResponseTrunksInnerTermination**](ListSipTrunks200ResponseTrunksInnerTermination.md) |  | [optional] 
**NumbersAttached** | **int** |  | [optional] 
**OutboundStatus** | **string** | Whether the trunk can place outbound calls. paused_billing: billing is stopped on the paying account (empty balance, overdue payment or account hold); outbound resumes once that is cleared. disabled: switched off by Zernio support. Null when it could not be read. Inbound calls ring in every state. | [optional] 
**CreatedAt** | **DateTime?** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

