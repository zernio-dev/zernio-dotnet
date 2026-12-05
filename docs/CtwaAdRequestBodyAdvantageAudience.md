# Zernio.Model.CtwaAdRequestBodyAdvantageAudience
Meta's Advantage+ audience expansion. `0` or `false` (default) keeps targeting strict; `1` or `true` lets Meta expand beyond the supplied targeting when its delivery system finds better matches. Booleans are sent to Meta as 1/0. Always sent on CREATE (Meta requires it).  With `1`, Meta takes `ageMin` only from 18 to 25 and fixes the maximum age at 65: a create with a higher `ageMin` or any `ageMax` below 65 answers 400 naming the field. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

