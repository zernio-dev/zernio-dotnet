# Zernio.Model.CommentAutomationActions
Actions taken when a comment automation fires. `likeComment` and `hideComment` act on the matched comment (comment trigger only); `sendCheckout` builds a live checkout from a connected store and DMs the untouched checkout link card. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LikeComment** | **bool** | Like the comment as the account. Facebook always; Instagram only for accounts connected through Facebook Login and allowlisted for likes while Meta reviews the permission. Otherwise the like is skipped and logged. | [optional] 
**HideComment** | **bool** | Hide the comment once the first DM has been attempted, so the private reply is never sent to an already hidden comment. | [optional] 
**SendCheckout** | [**CommentAutomationSendCheckoutAction**](CommentAutomationSendCheckoutAction.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

