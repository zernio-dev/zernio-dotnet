# Zernio.Model.CreateZernioManagedAdAccountRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ProfileId** | **string** | The profile to open the account in. | 
**VarTimeZone** | **string** | IANA time zone of the account, for example &#x60;Europe/Madrid&#x60;. Days of spend are counted in it. | 
**EnrollmentId** | **string** | The business the account is for: the &#x60;id&#x60; of one of the workspace&#39;s applications (&#x60;GET /v1/ads/managed/enrollment&#x60;, &#x60;enrollments&#x60;). Optional when the workspace has one business. | [optional] 
**CustomerLegalName** | **string** | The legal name of the business the ads are for. Without &#x60;enrollmentId&#x60;, it picks the business whose legal name matches exactly (case, punctuation and legal suffix aside). Required before the workspace has applied. | [optional] 
**Name** | **string** | The account&#39;s name. | [optional] 
**EndAdvertiserId** | **string** | Meta: the numeric id of your Facebook Page the ads are for. | [optional] 
**DsaPayor** | **string** | Meta: who pays for the ads, as the EU Digital Services Act asks. | [optional] 
**AlertEmail** | **string** | Where account alerts are emailed. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

