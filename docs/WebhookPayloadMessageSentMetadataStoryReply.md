# Zernio.Model.WebhookPayloadMessageSentMetadataStoryReply
Instagram only. The story this outgoing message replies to, set when the account answered a story from the native Instagram app. Same shape as `storyReply` on message.received. `storyUrl` is a Meta CDN link that expires about 24 hours after the story posted.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**StoryId** | **string** | The Instagram story ID the reply answers. | 
**StoryUrl** | **string** | Meta CDN URL for the story media. Expires about 24 hours after the story posted. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

