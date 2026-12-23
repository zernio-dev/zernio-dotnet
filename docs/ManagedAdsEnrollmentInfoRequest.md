# Zernio.Model.ManagedAdsEnrollmentInfoRequest
While pending: a detail Zernio's review needs from you (also emailed, and reminded after a day). Answer it with `POST /v1/ads/managed/enrollment/info-answer`. Null when there is none.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Send it as &#x60;requestId&#x60; with your answer. | 
**Request** | **string** | What the review needs. | 
**RequestedAt** | **DateTime?** |  | 
**Answer** | **string** | Your answer, once sent. | 
**AnsweredAt** | **DateTime?** |  | 
**DocumentCount** | **int** | Number of files attached to your answer (omitted when none). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

