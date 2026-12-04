# Zernio.Model.ManagedPageConnection
The Facebook Page step of a Meta ad account by Zernio: the Page its ads run as, shared with Zernio's business portfolio. Always `none` on Google and until a Meta account is open.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Status** | **string** | &#x60;approved&#x60; once ads can run as the Page; &#x60;pending&#x60; with the step left in &#x60;nextAction&#x60;. | 
**PageId** | **string** |  | 
**InstagramAccountId** | **string** | The Instagram account linked to the Page, when there is one. | 
**WaitingFor** | **string** | What a &#x60;pending&#x60; share waits for. Null otherwise. | 
**NextAction** | [**ManagedPageConnectionNextAction**](ManagedPageConnectionNextAction.md) |  | 
**FailureReason** | **string** |  | 
**ApprovedAt** | **DateTime?** |  | 
**CheckedAt** | **DateTime?** |  | 
**PickedAutomatically** | **bool** | Zernio chose the Page (the only one connected, or the one the account posts as most) rather than you naming it. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

