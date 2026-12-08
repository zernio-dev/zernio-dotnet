# Zernio.Model.UpdateTrackingSiteRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | [optional] 
**Pixels** | [**List&lt;TrackingSitePixel&gt;**](TrackingSitePixel.md) | The ad pixels the tag loads once consent allows, up to 20, one Microsoft UET tag at most. &#x60;null&#x60; or &#x60;[]&#x60; removes them. | [optional] 
**ConsentModeBridge** | **bool** | Write the site&#39;s consent banner into Google Consent Mode v2: a denied default in the EEA, UK and Switzerland where the page sets none, then each update. | [optional] 
**Domains** | **List&lt;string&gt;** | Hosts allowed to send events, such as &#x60;brand.com&#x60;. Events from any other origin are dropped. | [optional] 
**ConsentMode** | **TrackingSiteConsentMode** |  | [optional] 
**DestinationsMode** | **string** | &#x60;auto&#x60;: the profile&#39;s ad accounts get a forwarding rule for the site&#39;s conversions when it is set up. &#x60;manual&#x60;: only the forwarding rules you create. | [optional] 
**ConversionValue** | **string** | Which amount a purchase carries as its conversion value. | [optional] 
**CustomEvents** | [**List&lt;UpdateTrackingSiteRequestCustomEventsInner&gt;**](UpdateTrackingSiteRequestCustomEventsInner.md) | Up to 50, names unique ignoring case. &#x60;null&#x60; or &#x60;[]&#x60; removes them. | [optional] 
**CaptureLeads** | **bool** | Turn a submitted form with an email or phone into a lead, besides its Lead conversion. | [optional] 
**CaptureWidgets** | **bool** | Turn a booking or form submission in an embedded widget (Calendly, Cal.com, HubSpot, Typeform, Jotform) into a &#x60;Schedule&#x60; or &#x60;Lead&#x60;. | [optional] 
**LinksOnly** | **bool** | The site only uses Zernio tracking links and needs no tag: stops the install check and setup reminders. &#x60;false&#x60; waits for the tag again. | [optional] 
**CustomHostname** | **string** | A subdomain of one of the site&#39;s domains, never the domain itself. &#x60;null&#x60; removes it. | [optional] 
**ProxyPath** | **string** | The path your server forwards to the collector, such as &#x60;/zt&#x60;. &#x60;null&#x60; removes it. | [optional] 
**GoogleTagIds** | **List&lt;string&gt;** | Google tag ids such as &#x60;GTM-XXXXXXX&#x60;, &#x60;G-XXXXXXXXXX&#x60; or &#x60;AW-XXXXXXXXXX&#x60;, up to 10. &#x60;null&#x60; or &#x60;[]&#x60; removes them. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

