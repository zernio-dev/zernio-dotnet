# Zernio.Model.WebhookPayloadCommentUpdatedComment
The comment as it is after the change, in the shape of a `comment.received` comment (the same optional keys apply), plus `change` and `isHidden`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Platform comment ID | 
**PostId** | **string** | Internal post ID (null for posts not published through Zernio) | 
**PlatformPostId** | **string** | Platform&#39;s post ID | 
**Platform** | **string** | &#x60;facebook&#x60; or &#x60;tiktok&#x60;. | 
**Text** | **string** | Comment text. After an edit it is the new text. A hide or unhide event can carry no text, and then it is empty. | 
**Author** | [**WebhookPayloadCommentUpdatedCommentAuthor**](WebhookPayloadCommentUpdatedCommentAuthor.md) |  | 
**CreatedAt** | **DateTime** | Absent when the platform&#39;s event carries no creation time. | [optional] 
**IsReply** | **bool** | Absent when the platform&#39;s event does not say. | [optional] 
**ParentCommentId** | **string** |  | 
**Change** | **string** | &#x60;edited&#x60; on Facebook only: TikTok comments cannot be edited. | 
**IsHidden** | **bool** | Whether the comment is hidden after this change. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

