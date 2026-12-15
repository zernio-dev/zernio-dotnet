# Zernio.Model.CreateApiKeyRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | 
**ExpiresIn** | **int** | Days until expiry | [optional] 
**Scope** | **string** | &#39;full&#39; grants access to all profiles (default), &#39;profiles&#39; restricts to specific profiles | [optional] [default to ScopeEnum.Full]
**ProfileIds** | **List&lt;string&gt;** | Profile IDs this key can access. Required when scope is &#39;profiles&#39;. | [optional] 
**CanCreateProfiles** | **bool** | Allow a profile-scoped write key with the accounts group to create profiles and access the profiles it creates. | [optional] [default to false]
**Permission** | **string** | &#39;read-write&#39; allows all operations (default), &#39;read&#39; restricts to GET requests only | [optional] [default to PermissionEnum.ReadWrite]
**DisabledResourceGroups** | **List&lt;CreateApiKeyRequest.DisabledResourceGroupsEnum&gt;** | Resource groups to DISABLE on this key (opt-out denylist). Omit for a legacy full-access key.  A key with any group disabled:  - mints with the zrk_ prefix; - gets 403 with code&#x3D;insufficient_permissions and required_group on operations in disabled groups (each operation&#39;s group is published as x-resource-group); - can never manage API keys, invites, or member identity.  With &#39;messages&#39; disabled, the key cannot read or send direct messages through any API surface, and cannot create or edit a webhook subscription broader than itself. Existing subscriptions are governed by their own &#x60;disabledResourceGroups&#x60;, not this key&#39;s.  OAuth connector tokens resolve against the same registry, but their groups are not settable yet.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

