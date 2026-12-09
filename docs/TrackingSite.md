# Zernio.Model.TrackingSite

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**ProfileId** | **string** |  | [optional] 
**Name** | **string** |  | [optional] 
**Status** | **string** | &#x60;paused&#x60; while the workspace is over its free website events for the month with no payment method: the site records nothing until one is added. | [optional] 
**Install** | [**TrackingSiteInstall**](TrackingSiteInstall.md) |  | [optional] 
**StoreOrders** | **bool** | True when the store&#39;s orders reach Zernio from the store itself, so website purchases are forwarded but not counted twice. | [optional] 
**SiteKey** | **string** | Public key that names the site in the snippet, such as &#x60;zs_...&#x60;. | [optional] 
**Domains** | **List&lt;string&gt;** |  | [optional] 
**CustomHostname** | [**TrackingSiteCustomHostname**](TrackingSiteCustomHostname.md) |  | [optional] 
**Proxy** | [**TrackingSiteProxy**](TrackingSiteProxy.md) |  | [optional] 
**GoogleTagIds** | **List&lt;string&gt;** | The site&#39;s own Google tags (Tag Manager, GA4, Google Ads) its own-domain path relays to Google, so they load and measure from the site&#39;s domain. | [optional] 
**ConsentMode** | **TrackingSiteConsentMode** |  | [optional] 
**DestinationsMode** | **string** | &#x60;auto&#x60;: the profile&#39;s ad accounts get a forwarding rule for the site&#39;s conversions when it is set up. &#x60;manual&#x60;: only the forwarding rules you create. | [optional] 
**ConversionValue** | **string** | Which amount a purchase carries as its conversion value. | [optional] 
**CustomEvents** | [**List&lt;TrackingSiteCustomEventsInner&gt;**](TrackingSiteCustomEventsInner.md) | The site&#39;s own event names, each recorded as &#x60;as&#x60; and, when &#x60;conversion&#x60; is true, stored and forwarded as a conversion. | [optional] 
**CaptureLeads** | **bool** | A submitted form with an email or phone becomes a lead, besides its Lead conversion. | [optional] 
**CaptureWidgets** | **bool** | The tag turns a booking or form submission in an embedded widget (Calendly, Cal.com, HubSpot, Typeform, Jotform) into a &#x60;Schedule&#x60; or &#x60;Lead&#x60;. | [optional] 
**LinksOnly** | **bool** | The site only uses Zernio tracking links and needs no tag: its install is not checked and setup reminders stop. | [optional] 
**Pixels** | [**List&lt;TrackingSitePixel&gt;**](TrackingSitePixel.md) | The ad pixels the tag loads itself. In the EEA, UK and Switzerland none loads before the visitor accepts on the site&#39;s consent banner; elsewhere &#x60;consentMode&#x60; decides. | [optional] 
**ConsentModeBridge** | **bool** | The tag writes the answer on the site&#39;s consent banner into Google Consent Mode v2: denied by default in the EEA, UK and Switzerland, then updated. On for sites created from November 2026. | [optional] 
**Checks** | [**List&lt;TrackingSiteChecksInner&gt;**](TrackingSiteChecksInner.md) | One per setup step: &#x60;script&#x60; for the install, then one per ad account the site sends to, keyed by its platform and ids. | [optional] 
**Setup** | [**TrackingSiteSetup**](TrackingSiteSetup.md) |  | [optional] 
**TrackingStatus** | **string** | Whether the site&#39;s conversions reach an ad account. The first that applies:  - &#x60;tag_not_installed&#x60;: the tag has not been seen on the site yet (its &#x60;script&#x60; check has not passed). - &#x60;ready&#x60;: the tag was seen, and a forwarding rule sends the site&#39;s website events to an ad account on its profile. - &#x60;choose_ad_account&#x60;: one ad network has several ad accounts on the profile and none is linked: choose the one that gets the conversions. - &#x60;no_ad_account_linked&#x60;: the tag was seen, but no forwarding rule sends the site&#39;s events to an ad account.  Null for a live site Zernio has not evaluated yet (every site is evaluated at least hourly). &#x60;tracking_site.status_changed&#x60; fires when it changes.  | [optional] 
**TrackingStatusDetail** | **string** | &#x60;trackingStatus&#x60; in a sentence, with what to do next. | [optional] 
**CreatedAt** | **DateTime** |  | [optional] 
**UpdatedAt** | **DateTime** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

