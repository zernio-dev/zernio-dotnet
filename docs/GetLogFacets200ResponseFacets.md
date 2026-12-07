# Zernio.Model.GetLogFacets200ResponseFacets

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Status** | **Dictionary&lt;string, int&gt;** | Logs per status | 
**Type** | **Dictionary&lt;string, int&gt;** | Logs per log category | 
**Platform** | **Dictionary&lt;string, int&gt;** | Logs per platform | 
**Route** | **Dictionary&lt;string, int&gt;** | Most frequent API routes (route pattern to count) | 
**RouteTotal** | **int** | Distinct routes in the window | 
**Account** | **Dictionary&lt;string, int&gt;** | Most frequent connected accounts (account ID to count) | 
**AccountTotal** | **int** | Distinct accounts in the window | 
**Error** | **Dictionary&lt;string, int&gt;** | Most frequent error messages among failed logs | 
**ErrorTotal** | **int** | Distinct error messages in the window | 
**StatusCode** | **Dictionary&lt;string, int&gt;** | Logs per HTTP status code | 
**ApiKey** | **Dictionary&lt;string, int&gt;** | Most frequent API keys by request count (API key ID to count) | 
**ApiKeyTotal** | **int** | Distinct API keys in the window | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

