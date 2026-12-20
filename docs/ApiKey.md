# Zernio.Model.ApiKey

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**Name** | **string** |  | [optional] 
**KeyPreview** | **string** |  | [optional] 
**ExpiresAt** | **DateTime** |  | [optional] 
**CreatedAt** | **DateTime** |  | [optional] 
**Key** | **string** | Returned only once, on creation | [optional] 
**Scope** | **string** | &#39;full&#39; grants access to all profiles, &#39;profiles&#39; restricts to specific profiles | [optional] [default to ScopeEnum.Full]
**ProfileIds** | [**List&lt;ApiKeyProfileIdsInner&gt;**](ApiKeyProfileIdsInner.md) | Profiles this key can access (populated with name and color). Only present when scope is &#39;profiles&#39;. | [optional] 
**CanCreateProfiles** | **bool** | Additional creation permission for keys limited to selected profiles. Full-access keys do not need this permission. | [optional] 
**DeletedProfileCount** | **int** | Listed keys only. How many of the profiles this key is limited to were deleted: they are left out of profileIds but still limit the key, so a key with scope &#39;profiles&#39; and an empty profileIds reaches no profile. | [optional] 
**Permission** | **string** | &#39;read-write&#39; allows all operations, &#39;read&#39; restricts to GET requests only | [optional] [default to PermissionEnum.ReadWrite]
**DisabledResourceGroups** | **List&lt;ApiKey.DisabledResourceGroupsEnum&gt;** | Resource groups this key can NOT access (opt-out denylist). Absent or empty means legacy full access. Each operation&#39;s group is published as x-resource-group.  A key with any group disabled is a restricted key (zrk_ prefix) and can never manage API keys, invites, or member identity.  With &#39;messages&#39; disabled, the key cannot read or send direct messages through any API surface. It also cannot create or edit a webhook subscription broader than itself: no subscribing to, test-firing, redelivering, or reading delivery logs for message events.  Subscriptions created earlier, from the dashboard, or with a full-access key keep delivering whatever their own &#x60;disabledResourceGroups&#x60; allows. To restrict an existing integration end to end, restrict the subscription too.  OAuth connector tokens (AI assistants and MCP clients) resolve against the same registry, but their groups are not settable yet: treat an authorized connector as full access.  | [optional] 
**CreatedBy** | [**ApiKeyCreatedBy**](ApiKeyCreatedBy.md) |  | [optional] 
**IsActive** | **bool** | Whether the key can currently authenticate requests. | [optional] 
**RevokedReason** | **string** | Why the key was revoked, or null if not revoked. | [optional] 
**RevokedAt** | **DateTime?** | Timestamp when the key was revoked, or null if not revoked. | [optional] 
**RevokedBy** | [**ApiKeyRevokedBy**](ApiKeyRevokedBy.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

