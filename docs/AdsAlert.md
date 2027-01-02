# Zernio.Model.AdsAlert

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Stable for the same problem on the same entity. Pass it to POST /v1/ads/alerts/{alertId}/dismiss. | [optional] 
**Kind** | **string** |  | [optional] 
**Severity** | **string** | A &#x60;payment&#x60; alert is an &#x60;error&#x60; only with a real debt on Meta: a balance read in the last 36 hours, above zero and below the total spent.  It is a &#x60;warning&#x60; to check billing when Meta marks the ad account as unpaid and Zernio has no recent balance.  A recent balance that shows no failed payment raises no alert. The exception is an ad account whose live ads stopped spending this week while it has a balance: that is a &#x60;warning&#x60; too.  An alert from a Meta ad account status last read more than 48 hours ago is a &#x60;warning&#x60; that gives the date.  | [optional] 
**Title** | **string** |  | [optional] 
**Message** | **string** | What happened, in plain words. For a rejection or delivery issue, the platform&#39;s own reason when it gave one. | [optional] 
**Platform** | **string** |  | [optional] 
**PlatformAdAccountId** | **string** |  | [optional] 
**Entity** | [**AdsAlertEntity**](AdsAlertEntity.md) |  | [optional] 
**AdId** | **string** | The Zernio ad id when the entity is an ad, for GET /v1/ads/{adId}. | [optional] 
**AccountId** | **string** | The Zernio ads connection, on connection_lost and sync_failing alerts. | [optional] 
**Currency** | **string** |  | [optional] 
**DetectedAt** | **DateTime** |  | [optional] 
**Fix** | [**AdsAlertFix**](AdsAlertFix.md) |  | [optional] 
**Dismissed** | **bool** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

