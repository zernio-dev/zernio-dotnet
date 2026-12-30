# Zernio.Model.CommentAutomationDefinitionTrigger

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | &#x60;comment.keyword&#x60; for a comment on a post or reel. The &#x60;comment.received&#x60; event starts an event automation, not comment to DM. | 
**ProfileId** | **string** |  | 
**AccountId** | **string** | The account it answers on, on the profile. It cannot change once saved. | 
**PlatformPostId** | **string** | The platform post or story it answers, or the Meta ad id when targetType is ad. With platformPostId and postId both null, it answers every one on the account. Null with a postId: it answers nothing until that post publishes. One active automation per post. | [optional] 
**TargetType** | **string** | ad: platformPostId is a Meta ad id, an ad of the profile ad accounts running on this account, and a comment on any post of that ad answers: its placement and dynamic creative variants, its story and its Instagram media. comment.keyword on Instagram and Facebook only. | [optional] [default to TargetTypeEnum.Post]
**PostId** | **string** | A Zernio post. A scheduled one is answered once it publishes. | [optional] 
**PostTitle** | **string** |  | [optional] 
**Filter** | [**CommentAutomationFilter**](CommentAutomationFilter.md) |  | 
**Entry** | **List&lt;string&gt;** | The nodes a run starts at. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

