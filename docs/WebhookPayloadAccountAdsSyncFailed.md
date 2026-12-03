# Zernio.Model.WebhookPayloadAccountAdsSyncFailed
Webhook payload for `account.ads.sync_failed` events. Fired once per ad account when its ads stop syncing: no successful sync for 24 hours, or every live ad in it at the retry cap.  It does not fire again for the same ad account until `account.ads.sync_recovered`. Metrics for the ad account are stale meanwhile.  It does not fire while another active connection of the same user that does not need a reconnect has synced the ad account in the last 24 hours. It fires once none has, so `sync.lastSuccessfulSyncAt` can then be older than 3 days. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Stable webhook event ID: the dedupe key, also sent as the X-Zernio-Event-Id header and identical on every retry and redelivery. | 
**Profiles** | [**List&lt;WebhookProfilesInner&gt;**](WebhookProfilesInner.md) | The profiles this event belongs to, each with the externalId you set on it (null when none is set). Use it to route the event to your tenant without storing Zernio profile ids.  Present on every event tied to a profile, absent on events that belong to none. Events spanning several profiles (a post published to accounts of different profiles) list each once.  | [optional] 
**Test** | **bool** | Always true when present: only a sample sent by POST /v1/webhooks/test with an event carries it. Real deliveries never do. | [optional] 
**Truncated** | **bool** | Always true when present: the payload was over the delivery size limit (about 125 KB), so its longest text fields, such as an email body, were cut to fit. Fetch the full resource by its id for the cut text. | [optional] 
**Event** | **string** |  | 
**Account** | [**WebhookAdsSyncAccount**](WebhookAdsSyncAccount.md) |  | 
**AdAccount** | [**WebhookAdsSyncAdAccount**](WebhookAdsSyncAdAccount.md) |  | 
**Sync** | [**WebhookPayloadAccountAdsSyncFailedSync**](WebhookPayloadAccountAdsSyncFailedSync.md) |  | 
**Timestamp** | **DateTime** | UTC time at which Zernio generated this event. Retries and redeliveries keep the original value. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

