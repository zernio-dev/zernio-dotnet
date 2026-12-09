# Zernio.Model.ListCommentAutomations200ResponseAutomationsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**Name** | **string** |  | [optional] 
**Platform** | **string** |  | [optional] 
**Trigger** | **string** |  | [optional] 
**AccountId** | **string** |  | [optional] 
**PlatformPostId** | **string** |  | [optional] 
**TargetType** | **string** | ad: platformPostId is the Meta ad id the automation answers every post of. | [optional] 
**PostTitle** | **string** |  | [optional] 
**PostId** | **string** |  | [optional] 
**Keywords** | **List&lt;string&gt;** |  | [optional] 
**MatchMode** | **string** | How a keyword is compared with the comment. &#39;contains&#39; (default) matches anywhere, even inside another word (keyword &#39;app&#39; fires on &#39;happy&#39;). &#39;word&#39; matches the keyword only as a standalone word. &#39;exact&#39; requires the whole comment to be exactly the keyword. | [optional] 
**ExcludeKeywords** | **List&lt;string&gt;** | Comments containing one of these never trigger the automation, even when a trigger keyword also matches. Compared using the same matchMode. | [optional] 
**TypoTolerance** | **bool** | Only with matchMode&#x3D;word: also fire on close misspellings of a keyword (one edit for 4-7 character keywords, two from 8 up). Keywords shorter than 4 characters are never fuzzy-matched. | [optional] 
**DmMessage** | **string** | Instagram and Facebook only. On reply-only platforms (tiktok, threads, linkedin, youtube) every DM-leg field is omitted: dmMessage, dmMessageVariations, buttons, template, quickReplies, dmMedia, publicReplyPolicy, dedupeSameTextHours, actions, audience, followGate, dmDelaySeconds and alsoMatchInDms. | [optional] 
**Buttons** | [**List&lt;DmButton&gt;**](DmButton.md) | Inline DM buttons (up to 3). Omitted when none are set. | [optional] 
**Template** | [**CommentAutomationTemplate**](CommentAutomationTemplate.md) |  | [optional] 
**CommentReply** | **string** |  | [optional] 
**DmMessageVariations** | **List&lt;string&gt;** | Alternate DM texts rotated at random with dmMessage. Omitted when none. | [optional] 
**CommentReplyVariations** | **List&lt;string&gt;** | Alternate public replies rotated at random with commentReply. Omitted when none. | [optional] 
**LinkTracking** | **bool** | Whether link buttons in the DM are wrapped in a tracked redirect to count clicks. | [optional] 
**ClickTag** | **string** | Tag applied to a contact when they click a tracked link. | [optional] 
**DmDelaySeconds** | **int** | Seconds waited after the trigger before the DM is sent. Absent when the DM goes out immediately. | [optional] 
**CommentReplyDelaySeconds** | **int** | Seconds waited before the public reply is posted. Absent when it follows the DM immediately. | [optional] 
**AlsoMatchInDms** | **bool** | Whether these keywords also fire on a plain inbound DM. | [optional] 
**RepeatPolicy** | [**CommentAutomationRepeatPolicy**](CommentAutomationRepeatPolicy.md) |  | [optional] 
**DedupeSameTextHours** | **int** | Same-text dedupe window in hours. Omitted when off. | [optional] 
**PublicReplyPolicy** | **string** |  | [optional] 
**Actions** | [**CommentAutomationActions**](CommentAutomationActions.md) |  | [optional] 
**QuickReplies** | [**List&lt;CommentAutomationQuickReply&gt;**](CommentAutomationQuickReply.md) |  | [optional] 
**DmMedia** | [**CommentAutomationDmMedia**](CommentAutomationDmMedia.md) |  | [optional] 
**Audience** | [**CommentAutomationAudience**](CommentAutomationAudience.md) |  | [optional] 
**FollowGate** | [**CommentAutomationFollowGate**](CommentAutomationFollowGate.md) |  | [optional] 
**IsActive** | **bool** |  | [optional] 
**Stats** | [**CommentAutomationStats**](CommentAutomationStats.md) |  | [optional] 
**CreatedAt** | **DateTime** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

