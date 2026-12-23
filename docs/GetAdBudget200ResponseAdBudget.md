# Zernio.Model.GetAdBudget200ResponseAdBudget

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**State** | **string** | &#x60;not_enrolled&#x60; before applying, &#x60;in_review&#x60; while the application is reviewed, &#x60;rejected&#x60;, then &#x60;active&#x60;, &#x60;low&#x60; (the balance runs out soon), &#x60;empty&#x60; (nothing left) or &#x60;paused&#x60; (an account is paused for the budget). | 
**Currency** | **string** |  | 
**BalanceCents** | **int** | The balance available, in cents. Negative while something is owed. | 
**OwedCents** | **int** | What the balance is below zero (usually ad spend reported late); the next top-up pays it first. 0 when nothing is owed. | 
**OwedExplanation** | **string** | The sentence to show while something is owed. | 
**TotalBalanceCents** | **int** | The whole balance, as Billing shows it: balanceCents plus promo and bonus credit, less usage not posted yet. Absent before billing is set up. | [optional] 
**CreditCents** | **int** | Promo and bonus credit in totalBalanceCents. Ad spend never uses it; only balanceCents pays ads. 0 when there is none. | [optional] 
**InternalBilling** | **bool** | True for a Zernio internal-testing workspace, whose ads are not paid from the balance. | [optional] 
**AdsEverSpent** | **bool** | Whether these ad accounts by Zernio have spent anything yet. False for new accounts with no spend. | [optional] 
**NegativeBreakdown** | [**GetAdBudget200ResponseAdBudgetNegativeBreakdown**](GetAdBudget200ResponseAdBudgetNegativeBreakdown.md) |  | [optional] 
**FeeBps** | **int** | The Zernio fee on media spend, in basis points. Current managed ad spend has no platform fee. | 
**SpendTodayCents** | **int** |  | 
**FeeTodayCents** | **int** |  | 
**SpendMonthCents** | **int** |  | 
**FeeMonthCents** | **int** |  | 
**RunwayDays** | **int?** | Whole days of spend the balance covers at the last 7 days&#39; rate. Null without spend. | 
**LowBalance** | **string** | &#x60;low&#x60; under 2 days of spend, &#x60;critical&#x60; under 6 hours. | 
**RunsAboveCents** | **int?** | Ads run only while the balance is above this, in cents. At or under it, Zernio pauses ads at the next spend check. It comes from the spend guard and rises with fast spend or a large past balance. Null when the balance does not pay ads. | 
**ResumesAboveCents** | **int?** | Ads Zernio paused for the balance switch back on once it is above this, in cents. On Google accounts it equals &#x60;runsAboveCents&#x60;; elsewhere it is about twice it. Null when the balance does not pay the ads. | 
**FullSpeedAboveCents** | **int?** | Google: above this balance, in cents, your campaigns run at your own daily budgets. Under it, Zernio lowers them on Google so a day at twice the budget plus the fee fits the balance. Null where Zernio does not size budgets. | [optional] 
**FirstAdRunsAboveCents** | **int?** | Google, before any campaign has a budget: the balance, in cents, above which a first $1/day ad runs. Null otherwise. | [optional] 
**LiveDailyBudgetCents** | **int** | Google: the sum of the daily budgets that can deliver now on your accounts by Zernio, in cents before the fee, as they run on Google. The runway counts at least this plus the fee a day. 0 when none are known (Meta, or not synced yet). | [optional] 
**Enrollment** | [**GetAdBudget200ResponseAdBudgetEnrollment**](GetAdBudget200ResponseAdBudgetEnrollment.md) |  | 
**Accounts** | [**List&lt;GetAdBudget200ResponseAdBudgetAccountsInner&gt;**](GetAdBudget200ResponseAdBudgetAccountsInner.md) |  | 
**Pagination** | [**GetManagedAdsEnrollment200ResponsePagination**](GetManagedAdsEnrollment200ResponsePagination.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

