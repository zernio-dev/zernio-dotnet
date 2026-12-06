# Zernio.Model.ReserveRfPrediction201Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AdAccountId** | **string** |  | [optional] 
**Prediction** | [**RfPrediction**](RfPrediction.md) |  | [optional] 
**Warnings** | **List&lt;string&gt;** | Present only when the reserve succeeded but its details could not be read back from Meta. &#x60;prediction&#x60; then holds only &#x60;predictionId&#x60;: the reservation exists, so use it or release it with DELETE. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

