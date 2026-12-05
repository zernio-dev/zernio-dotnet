# Zernio.Model.CreateManagedAdsDocumentUpload201Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**UploadUrl** | **string** | PUT the file here with the &#x60;Content-Type&#x60; header set to &#x60;contentType&#x60;. | 
**DocumentKey** | **string** | Send this to &#x60;POST&#x60; or &#x60;PATCH /v1/ads/managed/enrollment&#x60; once uploaded. | 
**ContentType** | **string** |  | 
**MaxBytes** | **int** | The largest file accepted, in bytes (10 MB). | 
**ExpiresIn** | **int** | Seconds the link stays valid. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

