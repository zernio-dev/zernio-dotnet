# Zernio.Model.ListInboxConversations200ResponseDataInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Opaque conversation identifier. Pass it back verbatim to any /v1/inbox/conversations/{conversationId} route; do not assume a fixed format. | [optional] 
**Platform** | **string** |  | [optional] 
**AccountId** | **string** |  | [optional] 
**AccountUsername** | **string** |  | [optional] 
**PageId** | **string** | The bare Facebook Page id behind the account, for Facebook and Instagram connected through Facebook Login. Null when the account has no Facebook Page. | [optional] 
**ParticipantId** | **string** |  | [optional] 
**ParticipantName** | **string** |  | [optional] 
**ContentNotRetained** | **bool** | True when this team does not retain content, so the content fields of this row are null. Identifiers and metadata stay. | [optional] 
**ParticipantPicture** | **string** | Avatar URL, or null when none is known. Instagram serves a signed CDN link that expires after a few days. An expired or missing Instagram picture is re-fetched when the conversation is listed (at most every 6 hours per participant), so a refreshed link may appear on the next read. | [optional] 
**ParticipantVerifiedType** | **string** | X verified badge type. Only present for X conversations. | [optional] 
**BusinessScopedUserId** | **string** | WhatsApp only. Meta business-scoped user ID (BSUID), the stable identity anchor; present when Meta has sent it for this participant. | [optional] 
**WhatsappUsername** | **string** | WhatsApp only. The participant&#39;s WhatsApp username (e.g. &#x60;jane.shop&#x60;, no leading @). Not a stable identifier, because users can change it: useful for display, not recommended as an identity anchor. Captured from inbound messages, so older threads fill in on their next inbound. | [optional] 
**LastMessage** | **string** |  | [optional] 
**UpdatedTime** | **DateTime** |  | [optional] 
**UpdatedAt** | **DateTime** | When Zernio last wrote this conversation (a new message, a status change, participant details). The key &#x60;updatedSince&#x60; filters and orders on. Absent on a conversation read live from the platform. | [optional] 
**Status** | **string** |  | [optional] 
**UnreadCount** | **int?** | Number of unread incoming messages, capped at 1000. Read from a replica, so it can trail a conversation you just marked read by a few seconds. | [optional] 
**ThreadControl** | **string** | Present once a handover has touched the thread (WhatsApp, Facebook, Instagram). ai_agent: Meta Business Agent answers (WhatsApp) and new inbound arrive flagged metadata.standby; app: you hold control; other: another app does (a WhatsApp partner, or a Messenger / Instagram receiver such as Page Inbox). Change it with POST /v1/inbox/conversations/{conversationId}/thread-control. | [optional] 
**Folder** | **string** | Present only on items listed with folder&#x3D;requests: a Message Request the account has not accepted yet. | [optional] 
**IsGroup** | **bool** | iMessage only, true for a group thread. Manage it through the /v1/imessage/groups/{conversationId} endpoints. | [optional] 
**Url** | **string** | Direct link to open the conversation on the platform (if available) | [optional] 
**InstagramProfile** | [**ListInboxConversations200ResponseDataInnerInstagramProfile**](ListInboxConversations200ResponseDataInnerInstagramProfile.md) |  | [optional] 
**Metadata** | [**InboxConversationAdMetadata**](InboxConversationAdMetadata.md) |  | [optional] 
**AdAttribution** | [**ConversationAdAttribution**](ConversationAdAttribution.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

