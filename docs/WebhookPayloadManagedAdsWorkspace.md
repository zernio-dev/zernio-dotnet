# Zernio.Model.WebhookPayloadManagedAdsWorkspace
Webhook payload for the managed_ads.application.* and managed_ads.balance.low events. They belong to the workspace rather than a profile, so they carry no `profiles`. Otherwise the same as WebhookPayloadManagedAds.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Stable webhook event ID: the dedupe key, also sent as the X-Zernio-Event-Id header. It follows the entity and the state the event reports, so the same state is never sent under two ids. | 
**Test** | **bool** | Always true when present: only a sample sent by POST /v1/webhooks/test with an event carries it. Real deliveries never do. | [optional] 
**Event** | **string** |  | 
**WorkspaceId** | **string** |  | 
**EnrollmentId** | **string** | The business&#39;s application (enrollment) for ad accounts by Zernio. A workspace can hold several businesses. | 
**ManagedAdAccountId** | **string** | The ad account by Zernio. Null for application and balance events. | 
**Platform** | **string** |  | 
**PlatformAdAccountId** | **string** | The ad account&#39;s id at Google (customer id) or Meta (&#x60;act_&#x60; id). | 
**AccountId** | **string** | The connected Zernio ads account, once the ad account is connected. | 
**ProfileId** | **string** |  | 
**Reason** | **string** | What happened and what to do, in a sentence for people. | 
**Application** | [**WebhookPayloadManagedAdsApplication**](WebhookPayloadManagedAdsApplication.md) |  | [optional] 
**Account** | [**WebhookPayloadManagedAdsAccount**](WebhookPayloadManagedAdsAccount.md) |  | [optional] 
**FailureReason** | **string** | managed_ads.account.failed only: customer-safe reason code for why the account could not be opened. | [optional] 
**ClosesUnusedAt** | **DateTime** | managed_ads.account.unused_warned only: when Zernio closes the account if no campaign starts and Keep is not used. | [optional] 
**CloseReason** | **string** | managed_ads.account.settling and managed_ads.account.closed only. | [optional] 
**SettlingSince** | **DateTime?** | managed_ads.account.settling only: when settling started. | [optional] 
**Settled** | **bool** | managed_ads.account.closed only: true once final settlement ran; false when an unopened request closed directly. | [optional] 
**FinalSpendCents** | **int?** | managed_ads.account.closed only: final media spend charged on the account in US cents. | [optional] 
**FinalFeeCents** | **int?** | managed_ads.account.closed only: final Zernio fee charged on the account in US cents. | [optional] 
**DailyBudgetLimit** | [**WebhookPayloadManagedAdsDailyBudgetLimit**](WebhookPayloadManagedAdsDailyBudgetLimit.md) |  | [optional] 
**PauseReason** | **string** | managed_ads.account.paused only. | [optional] 
**PauseReasons** | **List&lt;WebhookPayloadManagedAdsWorkspace.PauseReasonsEnum&gt;** | managed_ads.account.paused only: every reason that applied. | [optional] 
**ResumedFrom** | **string** | managed_ads.account.resumed only. | [optional] 
**Verification** | [**WebhookPayloadManagedAdsVerification**](WebhookPayloadManagedAdsVerification.md) |  | [optional] 
**Balance** | [**WebhookPayloadManagedAdsBalance**](WebhookPayloadManagedAdsBalance.md) |  | [optional] 
**FundingUrl** | **string** | managed_ads.balance.low only: where to add funds. | [optional] 
**Ad** | [**WebhookPayloadManagedAdsAd**](WebhookPayloadManagedAdsAd.md) |  | [optional] 
**Review** | [**WebhookPayloadManagedAdsReview**](WebhookPayloadManagedAdsReview.md) |  | [optional] 
**Timestamp** | **DateTime** | UTC time at which Zernio generated this event (set once when the event payload is built, before delivery is queued). Retries and redeliveries keep the original value, so it reflects the event, not the delivery attempt. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

