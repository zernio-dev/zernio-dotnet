# Zernio.Model.GetAccountHealth200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AccountId** | **string** |  | [optional] 
**Platform** | **string** |  | [optional] 
**IntegrationLane** | **string** | TikTok only. The TikTok integration the account is connected through: business (TikTok for Business, Accounts API) or developer (the original integration). Absent on other platforms. | [optional] 
**SendCap** | [**GetAccountHealth200ResponseSendCap**](GetAccountHealth200ResponseSendCap.md) |  | [optional] 
**Push** | **string** | Google and Microsoft only: state of the provider change-notification subscriptions behind &#x60;message.received&#x60; and &#x60;calendar.event.*&#x60;. &#x60;pending&#x60; means a granted area has no live subscription yet (retried every 6 hours), &#x60;failed&#x60; that renewals keep failing (reconnect the account). | [optional] 
**Mailbox** | [**GetAccountHealth200ResponseMailbox**](GetAccountHealth200ResponseMailbox.md) |  | [optional] 
**SentItemsSync** | **string** | Microsoft only: how mail sent from the user&#39;s own mail client reaches &#x60;message.sent&#x60;. &#x60;poll&#x60; while Microsoft will not give Zernio a working Sent Items subscription for this mailbox (read every 5 minutes), &#x60;push&#x60; otherwise. | [optional] 
**Username** | **string** |  | [optional] 
**DisplayName** | **string** |  | [optional] 
**Status** | **string** | Overall health status | [optional] 
**TokenStatus** | [**GetAccountHealth200ResponseTokenStatus**](GetAccountHealth200ResponseTokenStatus.md) |  | [optional] 
**Permissions** | [**GetAccountHealth200ResponsePermissions**](GetAccountHealth200ResponsePermissions.md) |  | [optional] 
**Issues** | **List&lt;string&gt;** | List of issues found | [optional] 
**Recommendations** | **List&lt;string&gt;** | Actionable recommendations to fix issues | [optional] 
**OwnerUserId** | **string** | User id of the profile owner, not necessarily the team member who connected the account. | [optional] 
**DisconnectReason** | **string** | Why the connection is broken or its token refresh is failing, from the most recent current cause. Null when the connection is healthy, including when the account is unhealthy for another reason (analytics, messaging restriction, missing analytics scopes, Meta phone status), or when no cause is stored. | [optional] 
**DisconnectionType** | **string** | intentional: deliberately disconnected by the user or by Zernio (for example a plan downgrade), not a token failure. unintentional: token expired or revoked, or an auth failure. Null when disconnectReason is null. | [optional] 
**UnhealthySince** | **DateTime?** | When the earliest current stored cause was recorded (the start of the outage); for an intentional disconnect, when it was disconnected. Null when the connection is healthy, including when the account is unhealthy for another reason (analytics, messaging restriction, missing analytics scopes, Meta phone status), or when unknown. | [optional] 
**ProviderError** | [**AuthProviderError**](AuthProviderError.md) |  | [optional] 
**AnalyticsSync** | [**GetAllAccountsHealth200ResponseAccountsInnerAnalyticsSync**](GetAllAccountsHealth200ResponseAccountsInnerAnalyticsSync.md) |  | [optional] 
**AnalyticsOff** | [**AnalyticsOff**](AnalyticsOff.md) |  | [optional] 
**InboundActivity** | [**InboundActivity**](InboundActivity.md) |  | [optional] 
**PublishingRestriction** | [**GetAllAccountsHealth200ResponseAccountsInnerPublishingRestriction**](GetAllAccountsHealth200ResponseAccountsInnerPublishingRestriction.md) |  | [optional] 
**MessagingRestriction** | [**GetAccountHealth200ResponseMessagingRestriction**](GetAccountHealth200ResponseMessagingRestriction.md) |  | [optional] 
**CoexistenceHistorySync** | [**CoexistenceHistorySync**](CoexistenceHistorySync.md) |  | [optional] 
**PlatformConnection** | [**GetAccountHealth200ResponsePlatformConnection**](GetAccountHealth200ResponsePlatformConnection.md) |  | [optional] 
**LineWebhook** | [**GetAccountHealth200ResponseLineWebhook**](GetAccountHealth200ResponseLineWebhook.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

