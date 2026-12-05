# Zernio.Model.GetAdBudget200ResponseAdBudgetEnrollment
The application. Null before applying.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Status** | **string** | &#x60;awaiting_email_verification&#x60; until the code emailed to the contact email is confirmed, as &#x60;GET /v1/ads/managed/enrollment&#x60; says. | [optional] 
**Reason** | **string** |  | [optional] 
**LegalName** | **string** |  | [optional] 
**FeeAcceptedAt** | **DateTime** |  | [optional] 
**Review** | **string** | While &#x60;pending&#x60;: &#x60;automatic&#x60; while the automatic check decides it (usually a few minutes), &#x60;person&#x60; once a person at Zernio reviews it (usually within a business day). Null once decided. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

