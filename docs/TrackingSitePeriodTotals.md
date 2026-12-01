# Zernio.Model.TrackingSitePeriodTotals
A tracking site's page views over a period, as approximate distinct counts.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Visits** | **int** | Page views without bots or hits held as suspicious. | [optional] 
**Bots** | **int** | Page views from bots. | [optional] 
**Held** | **int** | Hits of any event held as suspicious (an automated browser, or a form bot that filled a hidden field), bots aside: stored, never sent to ad platforms and never counted in &#x60;visits&#x60;, &#x60;purchases&#x60;, &#x60;leads&#x60; or &#x60;checkouts&#x60;. | [optional] 
**Consented** | **int** | Page views with ad storage consent, at most &#x60;visits&#x60;. | [optional] 
**Purchases** | **int** | Purchases recorded on the site without hits held as suspicious. | [optional] 
**Recovered** | **int** | Purchases with ad consent for which no browser pixel fired, so only the server reported them. | [optional] 
**Leads** | **int** | Leads recorded on the site without bots or hits held as suspicious. | [optional] 
**Checkouts** | **int** | Checkouts started on the site without bots or hits held as suspicious. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

