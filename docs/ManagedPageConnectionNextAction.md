# Zernio.Model.ManagedPageConnectionNextAction
The one step left for a `pending` share. `type` is `reconnect_facebook` (reconnect the Facebook account `accountId`), `approve_in_business_settings` or `add_page_to_business_portfolio` (open `url`), or `create_business_portfolio` (send `request` with the customer's consent, `consent` being the sentence to show, or do it in Meta at `fallbackUrl`).

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** |  | 
**AccountId** | **string** |  | [optional] 
**Connect** | **string** |  | [optional] 
**Url** | **string** |  | [optional] 
**Request** | **string** |  | [optional] 
**Consent** | **string** |  | [optional] 
**FallbackUrl** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

