# Financial Tracker 1.0

## Conceptual Design Specification

**Status:** Working specification, initial structured review completed  
**Scope:** Approved decisions CD-001 through CD-019 and review resolutions FIN-001 through FIN-006  
**Purpose:** Authoritative conceptual reference for subsequent scenario validation and detailed design.

> **Mission:** Understand our financial position. Financial records are collected to support financial understanding, not recordkeeping for its own sake.

### Document conventions

- **Established** means the decision has been approved.
- **Deferred** means intentionally outside the initial release, although future expansion should remain possible.
- **Open** means a scenario or detailed business rule still needs validation.
- **BR** identifiers designate business rules; **UX** identifiers designate user-experience principles.
- Illustrative amounts and dates are examples, not actual household financial records.

## Decision register

| ID | Decision | Status |
|---|---|---|
| CD-001 | Financial understanding as the primary purpose | Established |
| CD-002 | Flexible financial ownership | Established |
| CD-003 | Historical financial tracking | Established |
| CD-004 | File imports and manual entry; future connections and bill pay | Established |
| CD-005 | Annual budgets with monthly allocations | Established |
| CD-006 | Individual holdings and asset allocation | Established |
| CD-007 | Dashboard with historical analysis | Established |
| CD-008 | Local Windows application with separated business logic | Established |
| CD-009 | Flexible financial account organization | Established |
| CD-010 | Linked transactions with split categorization | Established |
| CD-011 | Default categories with full customization | Established |
| CD-012 | Transaction reconciliation | Established |
| CD-013 | Manual valuations; future import and automation | Established, revised |
| CD-014 | Versioned annual budgets | Established |
| CD-015 | No annual budget carryforward | Established |
| CD-016 | Controlled editing with change history | Established, restored |
| CD-017 | Manual backup and restore | Established |
| CD-018 | Dashboard-centered navigation | Established |
| CD-019 | Windows account security | Established |

## 1. Foundational conceptual decisions

### CD-001: Application mission

**Decision:** Financial Tracker is a personal financial management application designed to provide a comprehensive, accurate, understandable view of household financial position.

It consolidates financial information, monitors income and expenses, evaluates budgets, tracks assets and liabilities, and measures net worth over time.

**Guiding principle:** Recordkeeping serves financial understanding. Transactions explain spending and cash flow; budgets evaluate plans; investments explain allocation; net worth shows changes in financial position.

### CD-002: Flexible financial ownership

**Decision:** Support individually and jointly owned accounts, assets, and liabilities, together with consolidated household reporting.

**Requirements**
- Associate financial records with individual or joint ownership.
- Provide owner-specific and household-wide reporting.
- Distinguish **ownership**, **account management**, and **report inclusion**.
- Do not let ownership determine transaction categorization or budgeting rules.
- Count jointly owned assets only once in consolidated household net worth.

**Guiding principle:** Ownership is recorded consistently and reused throughout the application.

### CD-003: Historical financial tracking

**Decision:** Preserve useful financial history without requiring complete records for all past periods.

**Requirements**
- Preserve transactions, spending categories, historical balances, asset valuations, and liabilities.
- Retain records after accounts become inactive or closed.
- Maintain continuity of an underlying mortgage obligation when only its servicer changes.
- Permit accounts or assets to begin tracking from a known opening date or value.
- Mark historical reports as **complete**, **partial**, or **estimated** as appropriate.

**Guiding principle:** Never present incomplete history as though it were fully accurate.

### CD-004: Financial data acquisition and integration

**Decision:** Initially use file-based transaction imports and manual entry; defer automated financial connections and electronic bill payment.

**Initial capabilities**
- Import CSV transactions from varying institution formats.
- Preview and review imports before acceptance.
- Flag potential duplicates without silently rejecting legitimate transactions.
- Categorize imports and preserve their provenance.
- Manually enter transactions, balances, valuations, and corrections.
- Apply identical financial rules to manually entered and imported data.

**Deferred capabilities**
- Institution connections for transactions, balances, and holdings.
- Periodic synchronization.
- Electronic bill scheduling, initiation, status, and reconciliation.

**Guiding principle:** Source of data must not change its financial interpretation.

### CD-005: Annual budgeting with monthly allocations

**Decision:** Annual category budgets are authoritative, with twelve monthly allocations that may be customized.

**Requirements**
- Distribute an annual amount evenly by default; permit seasonal monthly overrides.
- Require monthly allocations to sum to the annual amount.
- Calculate parent-category budgets from child-category budgets.
- Calculate actuals from eligible categorized transactions regardless of source.
- Exclude transfers and credit card payments from additional expense totals.
- Preserve historical budgets and actuals.
- Distinguish exceeding a monthly allocation from exceeding the annual budget.

**Example:** A $6,000 annual property-tax budget might allocate $3,000 in March and $3,000 in September, with $0 in other months.

### CD-006: Investment and asset tracking

**Decision:** Track individual holdings and asset allocation, without initially implementing comprehensive portfolio accounting.

**Supported concepts**
- Financial accounts: checking, savings, brokerage, 401(k), IRA, and other investment accounts.
- Holdings: stocks, funds, ETFs, bonds, Treasuries, cash, and other instruments.
- Physical assets: real estate, precious metals, and other valuable property.
- Holding attributes: identity, account, quantity, unit value, total value, asset class, valuation date, and ownership.
- Distinguish market-valued, periodically valued, and cash assets.

**Net worth integrity:** Count holdings and uninvested cash, not both those components and a duplicate account-level total.

**Deferred:** Trade history, cost basis, tax lots, gains, income analytics, and investment performance accounting.

### CD-007: Financial dashboard and historical analysis

**Decision:** Provide a consolidated dashboard with historical analysis and drill-down.

**Dashboard measures**
- Net worth, assets, liabilities, and cash position.
- Asset allocation and investment totals.
- Annual budget performance.
- Income and expense summaries.

**Historical reporting**
- Net worth and account-balance trends.
- Asset allocation changes.
- Monthly and annual income and spending comparisons.
- Budget and liability history.
- Clearly distinguish complete, partial, and estimated information.

**Drill-down examples**
- Net Worth → Assets → Investments → Brokerage → Holdings.
- Annual Expenses → Housing → Property Taxes → Transactions.

**Deferred:** Forecasts, retirement modeling, goals, and scenario analysis.

### CD-008: Deployment and architectural separation

**Decision:** Initially deliver a local Windows desktop application, with a clear separation of presentation, business logic, and persistence.

**Requirements**
- Work offline without a web server or cloud hosting.
- Store financial information locally and support backup, restore, and export.
- Keep financial calculations, reconciliation, import rules, transfer logic, and budget calculations outside UI code.
- Keep business services independent of Windows-specific UI technology.
- Allow future migration to a self-hosted web interface without intending to rewrite the financial engine.

**Constraint:** Web migration may require a new interface and additional security; reuse is an architectural objective, not a guarantee.

### CD-009: Flexible financial account organization

**Decision:** Accounts have independent identities and may be grouped by institution, type, ownership, purpose, or custom grouping.

**Requirements**
- Preserve account identity across institutional or servicing changes where the underlying obligation remains the same.
- Retain historical institution associations.
- Support active, inactive, and closed account states.
- Retain closed-account history while ordinarily hiding closed accounts from current summaries.
- Support multiple accounts at one institution and multiple owners.

**Business rules**
- **BR-009-01:** Each account has a unique identity.
- **BR-009-02:** Account identity is independent of current institution.
- **BR-009-03:** Ownership follows CD-002.
- **BR-009-04:** Closure does not delete history.
- **BR-009-05:** Accounts are not double-counted in net worth.

**Deferred:** Multi-currency handling and automated institution connections.

### CD-010: Linked transactions with split categorization

**Decision:** Use account-level transactions linked when they represent the same event, without a full double-entry general ledger.

**Requirements**
- Every transaction belongs to an account and retains its date, amount, and categorization.
- Link both sides of transfers and credit card payments.
- Permit expense splits across categories; split amounts must equal the transaction amount.
- Splitting changes budget classification, not the account-balance impact.
- Distinguish income, expense, transfer, credit card payment, investment activity, and adjustments.

**Business rules**
- **BR-010-01:** Every transaction belongs to an account.
- **BR-010-02:** Internal transfers are not income or expenses.
- **BR-010-03:** Credit card payments do not duplicate purchase expenses.
- **BR-010-04:** Splits reconcile to their original transaction.
- **BR-010-05:** Import and manual entry obey the same rules.
- **BR-010-06:** Linked events do not require full double-entry bookkeeping.
- **BR-010-07:** Closed accounts retain historical transactions.

**Out of scope:** General ledger, accounts payable/receivable, payroll, invoicing, and business financial statements. Future personal bill pay is distinct from business accounting.

### CD-011: Default categories with full customization

**Decision:** Supply a useful default income/expense hierarchy and permit users to customize it fully.

**Requirements**
- Create, rename, move, deactivate, and reactivate categories and subcategories.
- Preserve stable category identities and historical transaction associations.
- Use category hierarchy for budget rollups and drill-down.
- Allow categories that are not budgeted.
- Distinguish income, expenses, and non-budget financial activity.

**Business rules**
- **BR-011-01:** Category identity is persistent.
- **BR-011-02:** Names and hierarchy can change.
- **BR-011-03:** Deactivation preserves history.
- **BR-011-04:** Categorization is independent of entry source.
- **BR-011-05:** Hierarchy supports budget aggregation.
- **BR-011-06:** Income, expenses, and non-budget activity are distinguished.

**Historical hierarchy rule:** See FIN-006.

### CD-012: Account reconciliation

**Decision:** Support manual transaction reconciliation against financial institution statements; defer automated reconciliation.

**Requirements**
- Select account, statement period, and statement ending balance.
- Mark transactions **uncleared**, **cleared**, or **reconciled**.
- Compare cleared activity with statement balances and expose discrepancies.
- Preserve completed statement details and associated transactions.
- Warn and record changes to reconciled transactions.
- Include eligible expenses in budgets regardless of clearance status.

**Business rules**
- **BR-012-01:** Reconciliation belongs to an account.
- **BR-012-02:** Completed statement and transaction associations are preserved.
- **BR-012-03:** Reconciled transactions cannot be silently altered or deleted.
- **BR-012-04:** Corrections to reconciled items are recorded.
- **BR-012-05:** Discrepancies remain visible.
- **BR-012-06:** Clearance status does not control budget inclusion.

**Initial focus:** Checking, savings, and credit cards; investment and mortgage reconciliation may differ.

### CD-013: Manual asset valuations, future automation

**Decision:** **Revised to Option A.** Initial valuations are manual; imports and automated market prices are deferred.

**Requirements**
- Enter asset values or unit prices manually.
- Record effective date, source, and valuation history.
- Flag missing or stale valuations.
- Calculate precious-metal values from quantity and manually entered unit price.
- Use account balances for cash assets and manually estimated market values for property.

| Asset | Initial valuation method |
|---|---|
| Checking and savings | Recorded account balances |
| Stocks, ETFs, funds | Manually entered unit prices or values |
| Bonds and Treasuries | Manually entered prices or values |
| Precious metals | Quantity × manually entered unit price |
| Real estate and other property | Manually entered estimated value |

**Business rules**
- **BR-013-01:** Valuation identifies an asset or holding.
- **BR-013-02:** Valuation has an effective date.
- **BR-013-03:** Valuation has a source.
- **BR-013-04:** Historical valuations are preserved.
- **BR-013-05:** Missing or stale values are identifiable.
- **BR-013-06:** Valuations cannot double-count assets.
- **BR-013-07:** Future automated values obey the same calculation rules.

**Deferred:** Imported valuations, market data feeds, and scheduled updates. Historical selection is governed by FIN-002.

### CD-014: Versioned annual budgets

**Decision:** Preserve the original annual budget and each subsequent revision.

**Requirements**
- Each year begins with an original annual budget and twelve monthly allocations.
- Each revision creates an identifiable version with an effective date.
- Revisions can change annual amounts, monthly allocations, or both.
- Compare actual spending against original and current revised budgets.
- Preserve earlier versions and category rollups.

**Business rules**
- **BR-014-01:** Preserve original budgets.
- **BR-014-02:** Revisions create identifiable versions.
- **BR-014-03:** Prior versions remain reportable.
- **BR-014-04:** Monthly allocations sum to each version's annual total.
- **BR-014-05:** Parent budgets sum their children.
- **BR-014-06:** Actuals are independent of budget versions.
- **BR-014-07:** Reports identify the version used.
- **BR-014-08:** Historical comparisons do not silently replace original budgets.

**Example:** An original $6,000 maintenance budget revised to $8,000 and then $8,500 can be compared with $8,200 actual spending: $2,200 over original and $300 under latest revision.

**Carryforward:** Resolved by **CD-015: No automatic carryforward**.

### CD-015: No annual budget carryforward

**Decision:** Annual budgets are independent; no automatic carryforward of unused amounts or overruns.

**Requirements**
- Unused budget authority expires at year-end.
- Budget overruns do not reduce next year's budget.
- Users may consider previous results when setting the next year's amounts.
- Historical budget performance remains reportable.

**Business rules**
- **BR-015-01:** Allocations apply to their designated year.
- **BR-015-02:** Unused allocations do not carry forward.
- **BR-015-03:** Deficits do not carry forward.
- **BR-015-04:** Each year is budgeted independently.
- **BR-015-05:** Prior-year results remain available.

**Distinction:** Unused budget authorization is not money held in a bank account.

### CD-016: Controlled editing with change history

**Decision:** Users may correct financial records, but significant changes are traceable and reconciled items receive additional protection.

**Requirements**
- Permit transaction edits and corrections without duplicating financial activity.
- Record significant changes to amount, date, category, account, links, and deletion state.
- Preserve previous and new values, change timestamp, and reason when applicable.
- Warn before modifying reconciled records and identify affected reconciliations.
- Flag potential duplicate imports for review rather than automatically rejecting legitimate same-day, same-amount items.
- Ordinarily exclude deleted records from active calculations while retaining recoverable history when practical.

**Business rules**
- **BR-016-01:** Significant changes are traceable.
- **BR-016-02:** Prior audited values are preserved.
- **BR-016-03:** Reconciled transactions receive additional protection.
- **BR-016-04:** Corrections update all affected reports consistently.
- **BR-016-05:** Potential duplicates require review, not silent rejection.
- **BR-016-06:** Matching dates and amounts alone do not prove duplication.
- **BR-016-07:** Deleted records remain recoverable when practical.
- **BR-016-08:** Integrity rules apply to all entry sources.

### CD-017: Manual backup and restore

**Decision:** Initial release supports user-initiated backup, restore, and independent export. Automatic backups are deferred.

**Requirements**
- Allow a user-selected backup destination.
- Back up all information necessary to restore financial records.
- Confirm backup success or failure.
- Validate backups before restore; warn before replacing existing data.
- Prevent partial restore failures from corrupting current data.
- Export records in documented, accessible formats independently of backups.

**Business rules**
- **BR-017-01:** Backups are complete for restoration.
- **BR-017-02:** Backup operations are consistent.
- **BR-017-03:** Restore validates integrity first.
- **BR-017-04:** Failed restores do not corrupt existing records.
- **BR-017-05:** Replacing data requires explicit authorization.
- **BR-017-06:** Export is independent of proprietary backup format.

**Deferred:** Scheduled backups, retention, external/cloud backup integration, and automated verification.

**Distinction:** A backup restores the application; an export makes records usable elsewhere.

### CD-018: Dashboard-centered navigation

**Decision:** Use one primary application window, a persistent sidebar, functional areas, and drill-down views.

**Primary areas:** Dashboard, Transactions, Budgets, Accounts, Investments, Assets & Liabilities, Reports, Settings.

**Requirements**
- Dashboard is the default landing page.
- Present net worth, assets, liabilities, cash, allocation, budgets, income/expenses, and trends.
- Support navigation from summary to underlying details.
- Clearly distinguish editable data from calculated values and current from historical values.

**UX principles**
- **UX-018-01:** Understanding takes priority over data entry.
- **UX-018-02:** Navigation is consistent.
- **UX-018-03:** Summaries support drill-down where practical.
- **UX-018-04:** Users need not understand internal architecture.
- **UX-018-05:** Calculations stay outside the UI.
- **UX-018-06:** Editable and calculated values are distinct.
- **UX-018-07:** Current and historical information are identified.

**Deferred:** Custom dashboard layouts, saved views, alternate navigation, and web presentation.

### CD-019: Windows account security

**Decision:** Initial release relies on Windows account and file security, without a separate Financial Tracker password or application-managed database encryption.

**Requirements**
- Operate within the authenticated Windows session.
- Store data in a user-protected application-data location.
- Do not transmit financial records externally without an authorized feature.
- Avoid unnecessary sensitive information in logs.
- Treat backup and export files as sensitive.

**Explicit limitations**
- No separate application login, roles, or database encryption.
- An unlocked authorized Windows session can access the application.
- A copied, unencrypted database may be readable elsewhere.
- Full-disk encryption, if configured, is an operating-system protection rather than an application feature.

**Business rules**
- **BR-019-01:** No separate login in initial release.
- **BR-019-02:** Data is stored in a user-protected location.
- **BR-019-03:** No unauthorized external transmission.
- **BR-019-04:** Sensitive logs are minimized.
- **BR-019-05:** Reassess security before network access or automated financial connections.

**Deferred:** Database encryption, application authentication, auto-lock, encrypted backups, and multiuser permissions.

## 2. Structured design review resolutions

All six initial financial-model findings have been resolved. These resolutions supplement the established CD decisions and are binding conceptual rules.

| Finding | Approved resolution | Status |
|---|---|---|
| FIN-001 | Transaction-derived balances for transaction-based accounts | Resolved |
| FIN-002 | Latest valuation on or before report date | Resolved |
| FIN-003 | Holdings plus uninvested cash determine investment account value | Resolved |
| FIN-004 | Both accounts exist for internal transfers; manual entry creates both sides | Resolved |
| FIN-005 | Transaction date controls budget reporting | Resolved |
| FIN-006 | Preserve historical category structure | Resolved |

### FIN-001: Transaction-derived account balances

**Decision:** For transaction-based accounts, calculate the authoritative balance from an opening balance and subsequent recorded transactions. Institution-reported balances are reconciliation references.

**Business rules**
- **BR-FIN-001-01:** Transaction-derived balances are authoritative for transaction-based accounts.
- **BR-FIN-001-02:** Each such account has an opening balance and effective starting date.
- **BR-FIN-001-03:** Transactions preceding the opening balance date are not counted again.
- **BR-FIN-001-04:** Reported balances are comparison references, not automatic replacements.
- **BR-FIN-001-05:** Historical corrections recalculate affected balances.
- **BR-FIN-001-06:** Discrepancies are shown without automatically creating adjustments.

**Example:** $10,000 opening balance + $5,000 deposits − $3,000 withdrawals = **$12,000 calculated**. A bank-reported $11,800 balance produces a **$200 discrepancy**, not an automatic override.

**Qualification:** Market-valued investment accounts are addressed separately in FIN-003.

### FIN-002: Historical asset valuation selection

**Decision:** For a historical reporting date, use the most recent recorded valuation whose effective date is on or before that date.

**Business rules**
- **BR-FIN-002-01:** Select by valuation effective date.
- **BR-FIN-002-02:** Latest eligible prior valuation is authoritative.
- **BR-FIN-002-03:** Never use a future-effective valuation for an earlier report.
- **BR-FIN-002-04:** Show underlying valuation dates.
- **BR-FIN-002-05:** Flag assets without an eligible valuation as incomplete.
- **BR-FIN-002-06:** Identify stale valuations without inventing estimates.

**Example:** A home valued at $650,000 on January 1 and $675,000 on July 1 uses $650,000 for an April 30 historical report. No interpolation.

### FIN-003: Holdings-based investment account valuation

**Decision:** Investment account value is the sum of recorded holding values and uninvested cash. Institution-reported account totals are verification references.

**Business rules**
- **BR-FIN-003-01:** Sum holdings and uninvested cash.
- **BR-FIN-003-02:** Calculate holdings from recorded quantities and applicable unit values.
- **BR-FIN-003-03:** Count uninvested cash exactly once.
- **BR-FIN-003-04:** Institution totals are not authoritative overrides.
- **BR-FIN-003-05:** Show valuation discrepancies.
- **BR-FIN-003-06:** Do not add account totals again to underlying holdings in net worth.
- **BR-FIN-003-07:** Historical holding valuations follow FIN-002.

**Example:** $225,000 holdings + $20,000 cash = **$245,000 calculated account value**. A $250,000 reported total creates a visible **$5,000 difference**.

**Initial-scope assumption for scenario validation:** Holding quantities may be maintained manually; comprehensive transaction-derived position accounting remains deferred under CD-006.

### FIN-004: Internal transfer integrity and automatic counterpart creation

**Decision:** A completed internal transfer requires two existing Financial Tracker accounts. A manually entered transfer automatically creates both linked account transactions.

**Requirements**
- Treat the two account entries as one linked financial event.
- Do not count completed internal transfers as income or expenses.
- Keep net worth unchanged by the transfer itself.
- When importing, match existing counterpart transactions or leave a potential transfer pending review rather than blindly creating duplicates.
- Classify payments to external parties by financial purpose; not every external payment is an expense (for example, mortgage principal).

**Business rules**
- **BR-FIN-004-01:** Both accounts must exist for a completed internal transfer.
- **BR-FIN-004-02:** Both entries represent the same event.
- **BR-FIN-004-03:** Manual transfer entry creates both linked transactions.
- **BR-FIN-004-04:** Both entries are created atomically, or neither is created.
- **BR-FIN-004-05:** Internal transfers do not affect budget income or expense.
- **BR-FIN-004-06:** Internal transfers alone do not change consolidated net worth.
- **BR-FIN-004-07:** Imported counterparts are matched or explicitly resolved without duplication.
- **BR-FIN-004-08:** Corrections preserve both sides' consistency.
- **BR-FIN-004-09:** Deletion or reversal addresses both sides.

**Example:** A $5,000 checking-to-savings transfer creates −$5,000 in checking and +$5,000 in savings, with $0 net-worth and budget impact.

**Credit card payments:** Link checking withdrawal and card liability reduction; the original purchases, not the payment, are expenses.

### FIN-005: Transaction date determines reporting period

**Decision:** Use the date financial activity occurred for budgeting and income/expense reports. Preserve posting date when available for matching and reconciliation.

**Business rules**
- **BR-FIN-005-01:** Transaction date controls budget period.
- **BR-FIN-005-02:** Preserve posting date when available.
- **BR-FIN-005-03:** Posting date does not automatically replace transaction date.
- **BR-FIN-005-04:** Budget and spending reports use a consistent date basis.
- **BR-FIN-005-05:** Changing transaction date updates affected budget periods.
- **BR-FIN-005-06:** Changes to reconciled transactions follow CD-016.

**Example:** A grocery purchase on December 30, 2026, posting January 2, 2027, belongs to the **2026** budget.

**Import fallback:** If a file provides only one date, initially use that as transaction date, preserve its provenance, and allow correction.

### FIN-006: Preserve historical category organization

**Decision:** Historical budget reports use the category hierarchy applicable to the historical period, not a subsequently reorganized hierarchy.

**Business rules**
- **BR-FIN-006-01:** Historical reports use their period's hierarchy.
- **BR-FIN-006-02:** Reorganization does not silently rewrite past budget structures.
- **BR-FIN-006-03:** Preserve prior category relationships.
- **BR-FIN-006-04:** Category identities remain stable across changes.
- **BR-FIN-006-05:** Budget versions retain associated category structures.
- **BR-FIN-006-06:** Do not automatically substitute current hierarchy into historical reports.

**Example:** If Home Insurance was under Housing in 2026 and moved to Insurance in 2027, the 2026 budget still shows it under Housing.

## 3. Documentation review corrections

| Finding | Correction | Status in this file |
|---|---|---|
| DOC-001 | Remove duplicated CD-015 | Corrected |
| DOC-002 | Restore CD-016: Controlled Editing with Change History | Corrected |
| DOC-003 | Replace CD-014's undecided carryforward note with CD-015 reference | Corrected |

## 4. Deferred capabilities and project boundaries

**Deferred, not initial-release requirements:**
- Automated financial institution connections and electronic bill payment.
- Automated market valuations and imported valuation feeds.
- Comprehensive portfolio accounting, tax lots, and investment performance analytics.
- Forecasting, retirement modeling, and scenario analysis.
- Automated reconciliation and backups.
- Network/web deployment and the additional security it requires.
- Application-specific login, database encryption, and multiuser roles.
- Multi-currency handling and extensive dashboard customization.

**Outside the intended product scope:** A business accounting replacement with general ledger, payroll, invoicing, or accounts payable/receivable.

## 5. Remaining validation work

These are **scenario tests and implementation-detail questions**, not changes to approved decisions:

1. **Credit card purchase and payment:** Confirm one budget expense, linked payment entries, correct liability and net worth.
2. **Checking-to-brokerage transfer and investment purchase:** Confirm cash movement, holdings updates, and no duplicate net worth.
3. **Historical net worth:** Confirm opening dates, mortgage-servicer continuity, prior valuations, and completeness indicators.
4. **Budget revision and category move:** Confirm version comparisons and historical hierarchy preservation.
5. **Import matching:** Confirm legitimate same-day, same-amount checks survive duplicate review; unmatched transfers remain reviewable.
6. **Reconciliation and corrections:** Confirm audit history and impact on previously reconciled periods.
7. **Backup/restore:** Confirm complete, consistent restoration and separate accessible export.

**Open details for later specification:** How manually maintained holding quantities are dated and corrected; how stale a valuation may be before a warning; how transaction and posting dates interact with statement reconciliation; and the exact treatment of a pending imported transfer in provisional reports.

## 6. Approved amendment: Transaction reference/check numbers

**Approval status:** Established (approved December 2026).  
**Purpose:** Preserve optional check and institution reference identifiers and improve duplicate-review accuracy without silently discarding legitimate transactions.  
**Applies to:** CD-004 (imports), CD-010 (transactions), CD-016 (corrections), and the Transactions user interface.

### 6.1 Transaction reference requirements

| ID | Approved functional requirement |
|---|---|
| **FRD-TXN-001** | The application shall support an optional reference number for each financial transaction. |
| **FRD-TXN-002** | Reference numbers shall support numeric and alphanumeric values, including leading zeros. |
| **FRD-TXN-003** | Users shall be able to enter, view, and modify transaction reference numbers. |
| **FRD-TXN-004** | Reference numbers shall not be required for transaction creation or validation. |
| **FRD-TXN-005** | Reference numbers shall not be required to be unique across transactions or accounts. |

### 6.2 Import and duplicate-detection requirements

| ID | Approved functional requirement |
|---|---|
| **FRD-IMP-001** | CSV import shall support reference numbers when provided by the financial institution. |
| **FRD-IMP-002** | Duplicate detection shall consider available reference numbers when evaluating potential duplicates. |
| **FRD-IMP-003** | Transactions with identical dates and amounts but different reference numbers shall not be automatically rejected as duplicates. |
| **FRD-IMP-004** | Missing reference numbers shall not independently establish that transactions are duplicates. |
| **FRD-IMP-005** | The application shall preserve original imported reference numbers when users subsequently modify transaction information. |
| **FRD-IMP-006** | Ambiguous duplicate matches shall be presented for user review rather than automatically discarded. |

### 6.3 User interface requirement

| ID | Approved functional requirement |
|---|---|
| **FRD-UI-001** | The transaction interface shall provide an optional field labeled **Reference / Check Number**, available when creating, editing, viewing, and reviewing imported transactions. |


### 6.4 Acceptance scenarios

**A. Distinct physical checks:** Two checks in the same account on December 15 for $250, with reference numbers `1025` and `1026`, shall both be retained; matching dates and amounts must not cause automatic rejection.

**B. No reference number:** A CSV transaction without a reference number remains valid. Duplicate detection considers other available information, and absence of a reference alone does not prove duplication.

**C. Corrected imported reference:** An imported check with reference `001025` may be edited to display `1025`. The original imported reference remains available in import provenance, and reimport does not silently overwrite the correction.

**D. Potential duplicate:** Two imported records matching account, date, amount, and reference number may be flagged for review, but neither is automatically discarded solely because those fields match.

## 6.5 User Interface Preferences and Display Scaling

**Status:** Approved
**Related HLD Requirements:** HLD-UI-001 through HLD-UI-026

### Appearance and Theme Selection

| ID | Requirement |
|---|---|
| FRD-UI-002 | The application shall provide three appearance modes: Light, Dark, and System. |
| FRD-UI-003 | When System mode is selected, the application shall follow the operating system's application theme preference. |
| FRD-UI-004 | The selected appearance mode shall persist between application sessions. |
| FRD-UI-005 | Users shall be able to change the appearance mode without restarting the application. |

### List Zoom

| ID | Requirement |
|---|---|
| FRD-UI-006 | Data-oriented lists shall support zooming through Ctrl + Mouse Wheel. |
| FRD-UI-007 | Mouse-wheel scrolling without Ctrl shall continue to scroll the list normally. |
| FRD-UI-008 | Users shall be able to reset a list's zoom level to its default value using Ctrl + 0 when the list has focus. |
| FRD-UI-009 | Zoom preferences shall persist independently for each major list between application sessions. |

#### List Zoom Behavior

1. Ctrl + Mouse Wheel Up shall increase the list's display scale.
2. Ctrl + Mouse Wheel Down shall decrease the list's display scale.
3. Zooming shall affect list text, row dimensions, column headers, and associated spacing.
4. Zooming shall not change the application's overall display scale.
5. Zoom levels shall be constrained to a range of 70% to 200%, using 10-percentage-point increments, with the default level of 100% also available.
6. Zooming shall preserve the list's data, selection, and normal scrolling behavior.

### Windows Display Scaling

| ID | Requirement |
|---|---|
| FRD-UI-010 | The application shall support Windows display scaling, including 100%, 125%, 150%, and 200%. |
| FRD-UI-011 | The application shall remain readable and usable when moved between monitors with different display scaling settings. |

#### Display Scaling Behavior

1. Application text and controls shall scale appropriately with Windows display settings.
2. Controls, labels, and data shall not become clipped or inaccessible solely because of display scaling.
3. List zoom shall operate independently of Windows display scaling.
4. Users shall not be required to restart the application when moving between monitors with different scaling settings.

### 6.6 Acceptance Scenarios

**Scenario UI-01: Theme Persistence**

Given a user selects Dark mode and closes the application,
when the application is restarted,
then Dark mode shall remain selected and applied.

**Scenario UI-02: System Theme**

Given System mode is selected,
when the operating system changes its application theme preference,
then Financial Tracker shall update its effective appearance accordingly.

**Scenario UI-03: List Zoom**

Given the Transaction Register is displayed,
when the user holds Ctrl and scrolls the mouse wheel upward,
then the list's display scale shall increase without changing the scale
of other application components.

**Scenario UI-04: Independent Zoom Preferences**

Given the Transaction Register is set to 120% zoom and the Budget
Categories list is set to 90%,
when the application is restarted,
then each list shall retain its previously selected zoom level.

**Scenario UI-05: Zoom Reset**

Given a list is displayed at a nondefault zoom level,
when the user presses Ctrl + 0 while the list has focus,
then its zoom level shall return to 100%.

**Scenario UI-06: Windows Display Scaling**

Given Financial Tracker is running on a 4K monitor configured for
150% Windows scaling,
when the user navigates between application screens,
then text, controls, and data shall remain readable and accessible.

**Scenario UI-07: Mixed-DPI Monitors**

Given Financial Tracker is running on a monitor configured for
150% scaling,
when the application window is moved to a monitor configured for
100% scaling,
then the interface shall adapt without clipping controls or
requiring an application restart.

### Revision History

| Revision | Description | Status |
|---|---|---|
| UI Amendment 001 | Added appearance modes, theme persistence, list zoom, and Windows display scaling requirements. | Approved |


### 6.7 HLD traceability

| FRD requirement group | Proposed HLD mapping |
|---|---|
| FRD-TXN-001 through FRD-TXN-005 | HLD-TXN-033 through HLD-TXN-035 |
| FRD-IMP-001 through FRD-IMP-006 | HLD-IMP-001 through HLD-IMP-004 |
| FRD-UI-001 | Transaction presentation design (pending) |

**Traceability note:** These HLD identifiers remain proposed until separately approved. The FRD requirements above are approved.

## 7. Design readiness

**Current state:** Foundational conceptual decisions established and initial FIN-001 through FIN-006 review findings resolved. Documentation corrections incorporated. **Scenario-based validation remains before final conceptual design approval and detailed design.**

## 8. CSV Import Column Mapping and Financial Interpretation

**Status:** Approved by project owner, January 1, 2027  
**Applies to:** CD-004, CD-010, CD-016, FIN-005, FRD-IMP-001–006, and DESIGN-007.  
**Purpose:** Support configurable institution-specific CSV layouts while preserving the financial meaning and provenance of imported transactions.

### 8.1 Functional requirements

| ID | Requirement |
|---|---|
| **FRD-IMP-007** | Users shall be able to map CSV source columns to supported transaction properties before import, including the fields needed to create a valid AccountTransaction. |
| **FRD-IMP-008** | The application shall support varying CSV column names, positions, and arrangements, without requiring institutions to use a predefined format. |
| **FRD-IMP-009** | The mapping interface shall support transaction date, optional posting date, description, amount, and optional reference/check number, where supplied by the source. |
| **FRD-IMP-010** | The application shall support both signed-amount columns and separate debit/credit (withdrawal/deposit) amount columns. |
| **FRD-IMP-011** | Users shall be able to configure how source amount signs, debit/credit columns, or source direction indicators map to AccountMovementDirection (Increase/Decrease). The meaning shall be explicit for the target account. |
| **FRD-IMP-012** | Users shall be able to map source transaction-type values, such as Deposit, Withdrawal, Debit, and Credit, to account movement direction. These values shall not automatically establish Income or Expense classification. |
| **FRD-IMP-013** | Before committing imported transactions, the application shall preview normalized values, interpreted movement directions, proposed financial classifications, and any unresolved or invalid fields. |
| **FRD-IMP-014** | Users shall be able to save, name, select, modify, and reuse import mapping profiles for recurring CSV formats. Profiles shall remain distinct from individual transaction records and preserve the meaning of their mappings. |
| **FRD-IMP-015** | Invalid, contradictory, incomplete, or ambiguous mappings shall be identified before commit. Records lacking required information shall not be silently accepted, reclassified, or discarded. |

### 8.2 Financial interpretation rules

1. **Column mapping is not financial classification.** Mapping establishes the normalized source values used to construct a transaction candidate. AccountMovementDirection expresses whether the account balance increases or decreases; it does not by itself establish Income, Expense, Transfer, Investment activity, Adjustment, or other economic treatment.
2. A deposit or credit into an account may be income, an internal transfer, a refund, a liability adjustment, or another treatment. A withdrawal or debit may be an expense, transfer, investment purchase, liability principal payment, or other treatment. **Do not infer Income from Increase or Expense from Decrease alone.**
3. Source transaction-type fields may supply classification suggestions only where a saved, explicit mapping rule is applicable and unambiguous. Otherwise the candidate shall remain unclassified or require user review before it can become a valid AccountTransaction.
4. Any created AccountTransaction must have valid FinancialComponents whose amounts sum exactly to the transaction amount. Import and manual entry shall follow the same domain rules.
5. The target AccountId is selected or established in the import workflow, not inferred solely from a CSV column name. The target account's currency and classification rules apply.
6. TransactionDate controls budget reporting; PostingDate is preserved when provided. If only one source date exists, use it initially as TransactionDate and retain the source provenance for later correction.
7. Reference/check numbers remain optional TEXT, preserve leading zeros, and are not globally unique. Original source values shall be retained independently of later user edits.
8. Imported candidates that might be transfers or credit-card payments shall be resolved through linked-event validation. No unmatched counterpart shall be fabricated solely from a mapping rule.
9. Source records and mapping/profile identity used for normalization shall remain traceable to the accepted transaction, including the original raw values where practical.
10. A profile can prepopulate mappings and suggestions, but the user retains the ability to review and correct the interpretation before committing.

### 8.3 Import workflow requirements

The user-facing workflow shall:

1. Select a destination financial account and CSV file.
2. Select an existing mapping profile or create/edit a mapping for the file's columns and value conventions.
3. Parse and normalize source rows without creating financial transactions.
4. Validate required fields, amount/direction interpretation, dates, and optional reference numbers.
5. Apply explicit financial classification suggestions where supported, then identify records needing categorization, transfer review, or correction.
6. Preview candidate transactions, including source-to-destination mappings, interpreted directions, classifications, and errors/warnings.
7. Run potential-duplicate analysis and present ambiguous matches for user review without silently rejecting legitimate transactions.
8. Permit selective acceptance of valid records while leaving unresolved records for review. Each accepted financial event shall commit atomically with its provenance.
9. Preserve source values and mapping identity independently from editable transaction fields.

**Boundary:** These are functional requirements. Exact CSV parsing, profile persistence schema, automatic suggestion criteria, duplicate scoring, and commit algorithms belong to DESIGN-007 and its dependent detailed designs.

### 8.4 Acceptance scenarios

**IMP-MAP-01: Signed amount**  
Given a CSV row `Date,Description,Amount,Check Number` with `12/15/2026,Electric Company,-150.00,001025`, when the signed-amount mapping defines negative as account Decrease, then the preview shall show TransactionDate December 15, 2026, Amount $150.00, AccountMovementDirection Decrease, and ReferenceNumber `001025`. It shall not classify the row as Expense solely because the amount is negative.

**IMP-MAP-02: Separate debit/credit columns**  
Given `Posted,Payee,Debit,Credit,Reference` and a row with Debit `150.00`, Credit empty, when the mapping defines Debit as account Decrease, then the normalized candidate shall show a $150.00 decrease and preserve the supplied posting date. If a transaction date is not separately supplied, the single available date may initially be used as TransactionDate with source provenance retained.

**IMP-MAP-03: Source type indicator**  
Given `Transaction Date,Details,Value,Type` and a row with `150.00,Withdrawal`, when the profile maps Withdrawal to account Decrease, then the candidate shall show a decrease without assuming ordinary Expense classification.

**IMP-MAP-04: Transfer deposit**  
Given a $500 checking deposit, when the source indicates an Increase but does not establish financial purpose, then the application shall not automatically recognize $500 income. The record shall require classification or linked-transfer resolution.

**IMP-MAP-05: Saved profile**  
Given a previously saved institution-specific mapping profile, when another CSV with that format is imported, then the profile shall populate the mappings and conventions, and the user shall still be able to inspect and change them before commit.

**IMP-MAP-06: Ambiguous columns**  
Given a CSV containing two possible amount columns without an unambiguous configured interpretation, when normalization runs, then the row shall be flagged for review and shall not be silently committed.

**IMP-MAP-07: Legitimate duplicate-looking checks**  
Given two same-day, same-amount checks with distinct reference numbers, when the import is reviewed, then both shall remain available for acceptance and neither shall be silently rejected as a duplicate.

**IMP-MAP-08: Source preservation**  
Given an imported reference `001025` that is later edited to display `1025`, when the transaction is reviewed or the file is reimported, then the original imported reference shall remain available in provenance and shall not silently overwrite the correction.

### 8.5 Detailed-design traceability

- **DESIGN-007:** Expand the subject from *Import Matching* to **CSV Import Mapping, Interpretation, and Duplicate Detection**. Specify profile model and persistence, parsing/normalization, column and value mapping, direction interpretation, classification suggestions, preview, duplicate matching, review and selective commit.
- **DESIGN-003:** Amend import provenance schema as necessary to persist mapping profile identity, profile definitions and the mapping version used by an import batch. Do not silently modify an approved schema.
- **DESIGN-004:** Provide focused import-profile/provenance persistence contracts only when required by approved workflows.
- **DESIGN-005:** Continue using the same financial-event and component validation for accepted imported transactions as for manual transactions.
- **IMP-001:** Update the DESIGN-007 subject and acceptance criteria. Existing AGENT-040–043 import assignments may be refined after DESIGN-007 approval.

---

*Financial Tracker 1.0: understanding our financial position through consistent, explainable financial records.*


## Revision history

| Revision | Change | Status |
|---|---|---|
| Reference/check number amendment | Added FRD-TXN-001–005, FRD-IMP-001–006, FRD-UI-001, acceptance scenarios, and HLD traceability. Existing requirements preserved. | Approved |
| UI Amendment 001 | Added appearance modes, theme persistence, list zoom, and Windows display scaling requirements. | Approved |
| Import Mapping Amendment 001 | Added Section 8: FRD-IMP-007–015, financial interpretation rules, reusable mapping profiles, workflow and acceptance scenarios (IMP-MAP-01–08), and DESIGN traceability. | Approved requirements; detailed design pending |
