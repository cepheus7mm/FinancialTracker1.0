# Financial Tracker 1.0
## Conceptual Design Baseline, Version 1.0

**Status: APPROVED**  
**Scope:** CD-001–019, FIN-001–006, SV-001–007, CDR-001–006  
**Baseline principle:** Changes after approval require an explicit decision, rationale, impact review, and revision to this document.

> **Mission:** Understand our financial position. Accurate financial records serve understanding, not recordkeeping for its own sake.

**Approval basis:** Foundational design review, six financial-model findings, seven hypothetical scenario validations, and six substantive cross-decision resolutions. These are conceptual validations, not executable software tests.

## 1. Decision register

| Group | Decisions | Status |
|---|---|---|
| Foundational | CD-001 through CD-019 | Established |
| Financial-model review | FIN-001 through FIN-006 | Resolved |
| Scenario validation | SV-001 through SV-007 | Conceptually passed |
| Cross-decision review | CDR-001 through CDR-006 | Resolved |

## 2. Foundational conceptual decisions


### CD-001: Mission

**Decision:** A personal financial management application providing an accurate, understandable consolidated household financial picture.

**Requirements and constraints**
- Show cash flow, budget performance, assets, liabilities, and net worth.
- Every summary should be explainable from underlying financial records.


### CD-002: Flexible financial ownership

**Decision:** Support individual and joint ownership with consolidated and owner-specific reporting.

**Requirements and constraints**
- Distinguish ownership, account management, and report inclusion.
- Jointly owned assets contribute only once to household net worth.


### CD-003: Historical tracking

**Decision:** Preserve available history without requiring complete records before a known start date.

**Requirements and constraints**
- Retain account, transaction, valuation, mortgage, and budget history.
- Label incomplete or estimated historical information; never imply unsupported accuracy.


### CD-004: Data acquisition

**Decision:** Initially import CSV files and permit manual entry; defer automated connections and electronic bill pay.

**Requirements and constraints**
- Review imported records before acceptance; preserve source provenance.
- Apply identical business rules to manual and imported information.
- Use import history and partial import review per SV-005.


### CD-005: Annual budgeting

**Decision:** Annual budgets with twelve customizable monthly allocations.

**Requirements and constraints**
- Monthly allocations total the annual budget; default evenly distributed.
- Parent budgets equal child sums; actuals derive from eligible categorized transactions.
- Transfers and card payments do not double-count spending.


### CD-006: Holdings and asset allocation

**Decision:** Track individual investment holdings and physical assets, with basic purchases and sales.

**Requirements and constraints**
- Track holdings, quantities, accounts, classification, manual prices, and valuation dates.
- Purchases and sales automatically update cash and quantities together (SV-002).
- Opening positions are permitted (CDR-001).
- Defer tax lots, comprehensive cost basis, gains, and performance accounting.


### CD-007: Dashboard and historical reporting

**Decision:** Provide current financial dashboard and historical analysis with drill-down.

**Requirements and constraints**
- Show net worth, cash, assets, liabilities, allocation, budgets, income, and spending.
- Show trends and explain source data; identify incomplete and stale historical values.


### CD-008: Local deployment and separation

**Decision:** Initial Windows desktop application with UI, financial logic, and persistence separated.

**Requirements and constraints**
- Core operations run offline; no server or cloud required.
- Financial rules must not reside in UI code.
- Preserve potential future reuse of financial engine in a web application.


### CD-009: Account organization

**Decision:** Accounts have stable identities independent of current institution or servicer.

**Requirements and constraints**
- Organize by institution, type, owner, purpose, or custom grouping.
- Retain historical relationships and closed-account history.
- Mortgage servicing changes do not automatically create new debt.


### CD-010: Linked transactions and splits

**Decision:** Link related account entries and permit category splits without full double-entry accounting.

**Requirements and constraints**
- Internal transfers require two existing accounts; manual transfers create both sides atomically.
- Split amounts sum to the transaction amount.
- Credit card payments and investment principal are not ordinary budget expenses.
- No business general ledger, invoicing, payroll, or accounts payable/receivable.


### CD-011: Customizable categories

**Decision:** Provide defaults with full category customization and stable identities.

**Requirements and constraints**
- Rename, add, deactivate, reactivate, and reorganize categories without losing historical associations.
- Annual budget hierarchies are preserved; new midyear categories follow CDR-005.


### CD-012: Reconciliation

**Decision:** Manually reconcile statements with uncleared, cleared, and reconciled transaction states.

**Requirements and constraints**
- Preserve statements, balances, matched transactions, and reconciliation history.
- Reconciled financial corrections reopen financially affected reconciliations (SV-006, CDR-004).
- Clearance does not control budget inclusion.


### CD-013: Manual valuations

**Decision:** Use manual asset valuations initially, with future imported and automated pricing.

**Requirements and constraints**
- Preserve effective date, source, and historical values.
- Holdings use quantity times eligible recorded price; property uses manually entered estimates.
- Historical selection follows FIN-002 and stale warnings follow CDR-006.


### CD-014: Versioned annual budgets

**Decision:** Preserve original and every revised annual budget.

**Requirements and constraints**
- Each revision applies to the full budget year and has identifiable version/date.
- Revised monthly allocations total the annual amount.
- Reports distinguish original and revised budgets; actuals do not change on revision.


### CD-015: No carryforward

**Decision:** Each budget year stands independently.

**Requirements and constraints**
- Unused allocations do not carry forward; overruns do not reduce next-year budgets.
- Budget authorization is not cash reserved in an account.


### CD-016: Controlled editing

**Decision:** Allow corrections with significant change history and reconciliation safeguards.

**Requirements and constraints**
- Preserve old/new values, timestamps, and source information.
- Do not reject legitimate same-date, same-amount checks automatically.
- Financial corrections update affected reports and reconciliation status.


### CD-017: Backup and recovery

**Decision:** Manual backup, restore, and independent export.

**Requirements and constraints**
- Backup all financial records and relationships consistently.
- Restore replaces rather than merges, with validation and atomic failure protection.
- Version-aware restoration per SV-007; automatic backups deferred.


### CD-018: Dashboard-centered UX

**Decision:** One main window, persistent navigation, and summary-to-detail drill-down.

**Requirements and constraints**
- Areas include Dashboard, Transactions, Budgets, Accounts, Investments, Assets & Liabilities, Reports, Settings.
- Clearly distinguish editable from calculated and current from historical values.


### CD-019: Windows account security

**Decision:** Rely on Windows session/file security initially, without app login or app-managed database encryption.

**Requirements and constraints**
- Protect user data location and minimize sensitive logging.
- Treat backup/export files as sensitive.
- Reassess authentication and encryption before network access or automated connections.


## 3. Financial-model review resolutions

| ID | Resolution | Key rules |
|---|---|---|
| FIN-001 | Transaction-derived account balances | Opening balance/date plus subsequent transactions; institution balance is reconciliation reference, not automatic override. |
| FIN-002 | Prior historical valuation | Use latest effective valuation on or before reporting date; never future valuation or invented interpolation. |
| FIN-003 | Holdings-based investment valuation | Sum holding values and uninvested cash exactly once; reported institution totals are verification references. |
| FIN-004 | Linked internal transfers | Both accounts must exist; manual transfer creates both entries atomically; imported counterpart is matched or pending. |
| FIN-005 | Transaction date for reporting | Transaction date determines budget period; posting date retained when available for reconciliation. |
| FIN-006 | Historical category hierarchy | Reports retain category hierarchy applicable to budget year, independent of later changes. |

**Clarification:** FIN-003's former suggestion of manual-only holding quantities is superseded by SV-002 and CDR-001. Basic purchase/sale activity maintains quantities after an opening position.

## 4. Scenario validation outcomes

| ID | Scenario | Status |
|---|---|---|
| SV-001 | Credit card purchase and payment | Conceptually passed |
| SV-002 | Investment transfer, purchase, sale, and fees | Conceptually passed |
| SV-003 | Historical net worth and mortgage | Conceptually passed |
| SV-004 | Budget revisions and category changes | Conceptually passed |
| SV-005 | CSV imports, duplicates, and errors | Conceptually passed |
| SV-006 | Reconciliation and corrections | Conceptually passed |
| SV-007 | Backup, restore, and export | Conceptually passed |


### SV-001: Credit card balance representation

**Decision:** Display outstanding credit card debt as a positive liability amount (Option B).

**Requirements and constraints**
- BR-SV-001-01–06: Purchases increase debt and expense actuals; payments reduce cash and debt without a second expense.
- Overpayment credit balances are assets in consolidated reporting, not negative debt.
- Internal signed storage representation is a detailed-design choice.


### SV-002: Investment activity

**Decision:** Automatically update holdings on basic purchases/sales (Option B); fees are expenses (Option A).

**Requirements and constraints**
- BR-SV-002-01–08: Purchases/sales update brokerage cash and quantities atomically; principal is not ordinary income/expense; no double-counting.
- BR-SV-002-09–13: Fees are separately categorized expenses, not additions to market value; corrections update cash, holdings, and fees.
- Market prices remain manually recorded and independent of acquisition amount.


### SV-003: Historical net worth

**Decision:** Use date-appropriate holding quantities and hybrid mortgage balance tracking (Option C).

**Requirements and constraints**
- SV-003-01: Historical quantities equal opening quantities plus purchases minus sales through report date.
- BR-SV-003-01–08: Mortgage persists across servicers; principal derives from opening balance and activity, supplemented by verified checkpoints with dates/sources.
- Do not invent payments or conceal incomplete history.


### SV-004: Budget revisions and hierarchy

**Decision:** Full-year budget revisions (Option A) and one category hierarchy per budget year (Option A).

**Requirements and constraints**
- BR-SV-004-01–06: Preserve original and revised versions, monthly totals, and unchanged actuals.
- BR-SV-004-07–12: Preserve annual category structure and stable identities; hierarchy reorganizations apply next budget year.
- No carryforward per CD-015.


### SV-005: Import history and partial errors

**Decision:** Import history with transaction-level matching (Option B), and partial import with explicit review (Option B).

**Requirements and constraints**
- BR-SV-005-01–09: Persistent import identities, source associations, review decisions, and duplicate detection using available identifiers/check numbers rather than date/amount alone.
- BR-SV-005-10–17: Validate each record; allow valid records to be approved while invalid records remain excluded and reviewable.
- Never silently fabricate missing data or duplicate accepted transactions on reimport.


### SV-006: Reconciled corrections

**Decision:** Reopen affected reconciliations for financial changes (Option B).

**Requirements and constraints**
- BR-SV-006-01–08: Warn, preserve original reconciliation results, reopen impacted records, and require completion again.
- Nonfinancial category/description edits do not reopen reconciliation unless financial validity is affected.
- Linked corrections preserve both accounts.


### SV-007: Restore behavior and compatibility

**Decision:** Complete replacement restore (Option A) and version-aware backup compatibility (Option B).

**Requirements and constraints**
- BR-SV-007-01–07: Validate backup, obtain authorization, replace entire dataset atomically, never merge; preserve existing data if restore fails.
- BR-SV-007-08–14: Identify application/data-format versions, convert supported older backups, reject unsupported ones safely, and explain incompatibility.
- Export remains independent of full application backup.


## 5. Cross-decision consistency review

**Review outcome:** All six substantive findings resolved. CDR-007 (backup compatibility) is covered by SV-007; CDR-008 (backup security) is covered by CD-017/CD-019; CDR-009 (investment accounting boundary) is clarified by CD-006/SV-002/CDR-001.

| ID | Approved resolution | Status |
|---|---|---|
| CDR-001 | Opening holdings with subsequent transactions, Option B | Resolved |
| CDR-002 | Explicit mortgage checkpoint acceptance, Option B | Resolved |
| CDR-003 | Pending imported transfers and incomplete reporting, Option B | Resolved |
| CDR-004 | Reopen only financially affected reconciliations, Option C | Resolved |
| CDR-005 | Create categories immediately, budget inclusion deferred, Option A | Resolved |
| CDR-006 | Simple stale valuation warning, Option A | Resolved |


### CDR-001: Opening investment holdings

**Decision:** Establish opening quantities and brokerage cash at a known effective date, then maintain via purchases and sales (Option B).

**Requirements and constraints**
- BR-CDR-001-01: Allow opening quantity and date.
- BR-CDR-001-02: Do not require complete earlier trade history.
- BR-CDR-001-03: Subsequent purchases and sales update quantities.
- BR-CDR-001-04: Historical quantities use opening position and activity through reporting date.
- BR-CDR-001-05: Do not recount pre-opening trades.
- BR-CDR-001-06: Opening positions are not budget income/expenses.
- BR-CDR-001-07: Mark earlier unsupported history incomplete.


### CDR-002: Mortgage checkpoint discrepancy

**Decision:** Show calculated and verified principal, require explicit acceptance, preserve discrepancy and old calculation, then use accepted checkpoint as a new baseline (Option B).

**Requirements and constraints**
- BR-CDR-002-01: Record effective date and source.
- BR-CDR-002-02: Display differences.
- BR-CDR-002-03: Require explicit authorization.
- BR-CDR-002-04: Preserve original balance and discrepancy.
- BR-CDR-002-05: Accepted checkpoint starts subsequent calculations.
- BR-CDR-002-06: No fictional income, expense, or adjustment.
- BR-CDR-002-07: Do not silently rewrite earlier history.
- BR-CDR-002-08: Record acceptance in change history.


### CDR-003: Pending imported transfers

**Decision:** Record known account activity while leaving unmatched counterpart pending and consolidated reporting potentially incomplete (Option B).

**Requirements and constraints**
- BR-CDR-003-01: Imported transaction may be pending transfer.
- BR-CDR-003-02: Known transaction affects its account balance.
- BR-CDR-003-03: Do not automatically invent counterpart.
- BR-CDR-003-04: Exclude pending transfer from ordinary budget income/expense pending review.
- BR-CDR-003-05: Flag potential net worth incompleteness.
- BR-CDR-003-06: Complete only when both sides linked.
- BR-CDR-003-07: Do not duplicate activity on completion.
- BR-CDR-003-08: Preserve import and matching history.


### CDR-004: Reconciliation dependencies

**Decision:** Reopen only reconciliations whose financial validity is affected by an approved correction (Option C).

**Requirements and constraints**
- BR-CDR-004-01: Evaluate corrections against reconciliations.
- BR-CDR-004-02: Reopen financially affected reconciliations.
- BR-CDR-004-03: Leave unaffected reconciliations completed.
- BR-CDR-004-04: Evaluate dependent later periods.
- BR-CDR-004-05: Check both accounts for linked events.
- BR-CDR-004-06: Preserve original reconciliation history.
- BR-CDR-004-07: Reopened items require completion again.
- BR-CDR-004-08: Update affected balances and reports.


### CDR-005: Midyear category creation

**Decision:** Allow new transaction categories immediately but do not automatically alter current-year budget hierarchy (Option A).

**Requirements and constraints**
- BR-CDR-005-01: Create categories at any time.
- BR-CDR-005-02: Use immediately for categorization.
- BR-CDR-005-03: Do not automatically modify current-year budget structure.
- BR-CDR-005-04: Include unbudgeted activity in income/expense reporting.
- BR-CDR-005-05: Distinguish unbudgeted spending.
- BR-CDR-005-06: May include in following budget year.
- BR-CDR-005-07: Preserve historical hierarchy and identities.


### CDR-006: Stale historical valuations

**Decision:** Use most recent eligible valuation with date and a simple age-based stale warning (Option A).

**Requirements and constraints**
- BR-CDR-006-01: Follow FIN-002.
- BR-CDR-006-02: Show effective date.
- BR-CDR-006-03: Warn beyond applicable freshness threshold.
- BR-CDR-006-04: Keep stale values eligible for net worth.
- BR-CDR-006-05: Flag missing eligible valuations.
- BR-CDR-006-06: Do not invent replacement estimates.
- BR-CDR-006-07: Distinguish missing from stale information.
- Specific age thresholds belong to detailed design.


## 6. Initial release boundaries

**Included:** Local Windows application; individual/joint ownership; accounts and historical balances; CSV imports and manual entry; linked transfers and split categorization; annual versioned budgets; basic holding purchases/sales; manual valuations; mortgage checkpoints; reconciliation and change history; dashboards; manual backup, restore, and export.

**Deferred:** Automated bank/brokerage connections, bill payment, market feeds, automated backups/reconciliation, comprehensive portfolio accounting (tax lots, cost basis, gains, performance), forecasting and retirement modeling, cloud/web hosting, application-specific authentication and database encryption, multi-currency.

**Excluded:** Business general ledger, payroll, invoices, accounts payable/receivable, and replacement of business accounting software.

## 7. Detailed-design handoff and change control

The conceptual baseline is approved. Detailed design must define, without changing approved behavior:

1. Data model and financial event identities, including linked transfers and holding updates.
2. Import formats, review workflow, provenance, and duplicate matching mechanics.
3. Historical quantity calculation and opening holdings.
4. Mortgage checkpoint baseline and discrepancy audit representation.
5. Reconciliation dependency evaluation and correction workflow.
6. Category reporting for unbudgeted midyear additions.
7. Stale valuation thresholds and display behavior.
8. Backup integrity, supported format conversions, and safe replacement mechanics.
9. UI architecture, storage, security, and testing strategy.

**Change-control rule:** Any proposed change to an approved financial behavior must identify affected CD, FIN, SV, and CDR decisions, explain the rationale, and be approved before implementation. Technical choices may be made during detailed design provided they preserve these rules.

## 8. Baseline approval statement

> **Conceptual Design Status: APPROVED, Version 1.0**  
> Financial Tracker 1.0 has completed its foundational conceptual design, financial-model review, scenario-based validation, and cross-decision consistency review. The approved baseline establishes intended behavior, financial integrity requirements, functional boundaries, and architectural principles. Detailed design may proceed subject to consistency with this baseline.

*This is a conceptual baseline, not evidence that executable software has been implemented or tested.*


### Revision history

- **1.0:** Original approved conceptual baseline.
- **1.1 (proposed):** FRD-REV-001 clarifies physical assets, asset classification, net-worth participation, and single-bucket investment allocation. Original Version 1.0 approval remains intact pending acceptance of this revision.
