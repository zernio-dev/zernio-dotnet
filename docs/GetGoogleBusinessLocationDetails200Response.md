# Zernio.Model.GetGoogleBusinessLocationDetails200Response
`success`, `accountId`, `locationId` and `location` are always present. Every other field is Google's own location data, limited to `readMask`. Google omits a field that has no value, so treat those as optional. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Success** | **bool** |  | 
**AccountId** | **string** |  | 
**LocationId** | **string** |  | 
**Location** | [**GetGoogleBusinessLocationDetails200ResponseLocation**](GetGoogleBusinessLocationDetails200ResponseLocation.md) |  | 
**Title** | **string** | Business name | [optional] 
**RegularHours** | [**GetGoogleBusinessLocationDetails200ResponseRegularHours**](GetGoogleBusinessLocationDetails200ResponseRegularHours.md) |  | [optional] 
**SpecialHours** | [**GetGoogleBusinessLocationDetails200ResponseSpecialHours**](GetGoogleBusinessLocationDetails200ResponseSpecialHours.md) |  | [optional] 
**Profile** | [**GetGoogleBusinessLocationDetails200ResponseProfile**](GetGoogleBusinessLocationDetails200ResponseProfile.md) |  | [optional] 
**WebsiteUri** | **string** |  | [optional] 
**PhoneNumbers** | [**GetGoogleBusinessLocationDetails200ResponsePhoneNumbers**](GetGoogleBusinessLocationDetails200ResponsePhoneNumbers.md) |  | [optional] 
**Categories** | [**GetGoogleBusinessLocationDetails200ResponseCategories**](GetGoogleBusinessLocationDetails200ResponseCategories.md) |  | [optional] 
**ServiceItems** | [**List&lt;GetGoogleBusinessLocationDetails200ResponseServiceItemsInner&gt;**](GetGoogleBusinessLocationDetails200ResponseServiceItemsInner.md) | Services offered (returned when readMask includes &#39;serviceItems&#39;) | [optional] 
**Name** | **string** | Google resource name, &#x60;locations/{locationId}&#x60; | [optional] 
**Latlng** | [**GetGoogleBusinessLocationDetails200ResponseLatlng**](GetGoogleBusinessLocationDetails200ResponseLatlng.md) |  | [optional] 
**StorefrontAddress** | [**GetGoogleBusinessLocationDetails200ResponseStorefrontAddress**](GetGoogleBusinessLocationDetails200ResponseStorefrontAddress.md) |  | [optional] 
**ServiceArea** | [**GetGoogleBusinessLocationDetails200ResponseServiceArea**](GetGoogleBusinessLocationDetails200ResponseServiceArea.md) |  | [optional] 
**OpenInfo** | [**GetGoogleBusinessLocationDetails200ResponseOpenInfo**](GetGoogleBusinessLocationDetails200ResponseOpenInfo.md) |  | [optional] 
**Metadata** | [**GetGoogleBusinessLocationDetails200ResponseMetadata**](GetGoogleBusinessLocationDetails200ResponseMetadata.md) |  | [optional] 
**MoreHours** | [**List&lt;GetGoogleBusinessLocationDetails200ResponseMoreHoursInner&gt;**](GetGoogleBusinessLocationDetails200ResponseMoreHoursInner.md) | Extra hours for a department or a type of customer | [optional] 
**StoreCode** | **string** | Your own identifier for the location (returned when readMask includes &#39;storeCode&#39;) | [optional] 
**LanguageCode** | **string** | Language of the location (returned when readMask includes &#39;languageCode&#39;) | [optional] 
**Labels** | **List&lt;string&gt;** | Your private tags (returned when readMask includes &#39;labels&#39;) | [optional] 
**RelationshipData** | [**GetGoogleBusinessLocationDetails200ResponseRelationshipData**](GetGoogleBusinessLocationDetails200ResponseRelationshipData.md) |  | [optional] 
**AdWordsLocationExtensions** | [**GetGoogleBusinessLocationDetails200ResponseAdWordsLocationExtensions**](GetGoogleBusinessLocationDetails200ResponseAdWordsLocationExtensions.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

