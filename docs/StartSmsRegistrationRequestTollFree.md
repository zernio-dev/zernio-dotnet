# Zernio.Model.StartSmsRegistrationRequestTollFree
Required for toll_free. Text fields take up to 500 characters.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**BusinessName** | **string** |  | 
**CorporateWebsite** | **string** |  | 
**PhoneNumbers** | **List&lt;string&gt;** |  | 
**UseCase** | **string** | Toll-free use case category, such as 2FA, Order Notifications, Appointments, General Marketing or Mixed. Any other value answers 400 with the full list. | 
**UseCaseSummary** | **string** |  | 
**ProductionMessageContent** | **string** |  | 
**OptInWorkflow** | **string** | How recipients opt in to your messages. | 
**OptInWorkflowImageUrls** | **List&lt;string&gt;** | Screenshot URL(s) showing the opt-in flow (at least one). | 
**MessageVolume** | **string** | Expected monthly message volume tier. | 
**AdditionalInformation** | **string** |  | 
**BusinessAddr1** | **string** |  | 
**BusinessAddr2** | **string** |  | [optional] 
**BusinessCity** | **string** |  | 
**BusinessState** | **string** |  | 
**BusinessZip** | **string** |  | 
**BusinessContactFirstName** | **string** |  | 
**BusinessContactLastName** | **string** |  | 
**BusinessContactEmail** | **string** |  | 
**BusinessContactPhone** | **string** |  | 
**BusinessRegistrationNumber** | **string** |  | 
**BusinessRegistrationType** | **string** | e.g. EIN (US), Companies House (UK), ABN (AU). | 
**BusinessRegistrationCountry** | **string** | ISO 3166-1 alpha-2. | 
**EntityType** | **string** | Type of organisation. The toll-free registry refuses a request without it, so leaving it out answers 400. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

