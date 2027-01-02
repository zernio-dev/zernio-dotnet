# Zernio.Model.UpdateManagedAdsEnrollmentRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**EnrollmentId** | **string** | Which business, when several wait (the &#x60;id&#x60; from &#x60;GET /v1/ads/managed/enrollment&#x60;, &#x60;enrollments&#x60;). Optional with one. | [optional] 
**RegisteredAddress** | **string** |  | [optional] 
**RegistrationDocumentKey** | **string** | The &#x60;documentKey&#x60; of an uploaded company registration document. | [optional] 
**RepresentativeIdDocumentKey** | **string** | The &#x60;documentKey&#x60; of an uploaded photo ID (passport, ID card or driving licence) of the authorized representative. | [optional] 
**SectorLicenceDocumentKey** | **string** | The &#x60;documentKey&#x60; of an uploaded sector licence or network certification for regulated verticals (pharma, online gambling, financial products, political ads). Await Zernio staff approval before launching ads. | [optional] 
**ReplaceOnSuspension** | **bool** | Whether a Google account closed for inactivity should be replaced automatically. Meta is not available yet. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

