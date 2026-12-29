# Zernio.Model.AdTreeAdSetBudget
Effective budget at this level (back-compat). For CBO campaigns this mirrors the parent campaign's budget; for ABO this is the ad-set-specific budget. Use `adSetBudget` / parent `campaignBudget` + `budgetLevel` to disambiguate.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Amount** | **decimal** |  | [optional] 
**Type** | **string** |  | [optional] 
**Daily** | **decimal** | LinkedIn and X only. The daily budget (LinkedIn: the campaign&#39;s &#x60;dailyBudget&#x60;; X: the line item&#39;s &#x60;daily_budget_amount_local_micro&#x60;). Both allow a daily AND a lifetime budget together, which &#x60;amount&#x60;/&#x60;type&#x60; cannot express (daily wins there); read &#x60;daily&#x60; and &#x60;lifetime&#x60; to see both. | [optional] 
**Lifetime** | **decimal** | LinkedIn and X only. The lifetime total (LinkedIn: the campaign&#39;s &#x60;totalBudget&#x60;; X: the line item&#39;s &#x60;total_budget_amount_local_micro&#x60;), readable even when a daily budget is also set. | [optional] 
**Pacing** | **string** | LinkedIn only. The campaign&#39;s &#x60;pacingStrategy&#x60;: how LinkedIn spreads the budget. &#x60;LIFETIME&#x60; optimizes delivery over the campaign&#39;s whole run. Absent when LinkedIn reports none; the list is open. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

