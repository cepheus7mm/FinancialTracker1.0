# Financial Tracker 1.0

# DESIGN-002: Domain Contracts

| Field | Value |
|---|---|
| Document ID | DESIGN-002 |
| Version | 1.0 consolidated draft |
| Status | Sections A–E and Consistency Amendment 001 approved in design discussion; consolidated document pending final closure approval |
| Date | December 31, 2026 |
| Authority | Project Owner |
| Architectural baseline | HLD-001 v2.0 |
| Functional baseline | Conceptual Design Specification |
| Governing standards | SES-001 |
| Implementation authorized | **No** |

## 1. Purpose and authority

This document consolidates the approved DESIGN-002-A through DESIGN-002-E domain-contract specifications and all eight approved resolutions in DESIGN-002 Consistency Amendment 001. It establishes domain responsibilities, identities, value objects, aggregate boundaries, authoritative calculations, invariants, and verification expectations for subsequent detailed design.

The approved HLD and functional requirements remain controlling. If a conflict is discovered, it must be resolved through documented design change rather than silently implemented. This document is not SQL DDL, repository implementation, a UI specification, or authorization to code.

### 1.1 Approval history

| Item | Subject | Discussion status |
|---|---|---|
| DESIGN-002-A | Money, AccountBalance, CurrencyCode | Approved |
| DESIGN-002-B | Identifiers and Account | Approved |
| DESIGN-002-C | Transactions and Financial Events | Approved |
| DESIGN-002-D | Supporting financial entities | Approved |
| DESIGN-002-E | Supporting contracts and invariants | Approved |
| DESIGN-002-AMD-001 | CR-001 through CR-008 | Approved |
| DESIGN-002-APR-001 | Final closure record | Draft; final approval not yet recorded |

## 2. DESIGN-002-A: Financial value objects

### 2.1 CurrencyCode

**Responsibility:** Identify a currency, without conversion, exchange-rate handling, or presentation formatting.

- Immutable sealed record with normalized three-character uppercase `Code`.
- Reject null, empty, malformed, or unsupported codes; only `USD` is initially supported.
- Equality is based on normalized currency identity.
- Provide creation/validation, equality, and canonical string representation.
- Design for future currency identity without authorizing multi-currency accounting.

### 2.2 Money

**Responsibility:** Represent a nonnegative monetary magnitude, not its account effect.

| Property | Type | Rule |
|---|---|---|
| Amount | decimal | Nonnegative, at most two decimal places |
| Currency | CurrencyCode | Supported currency, initially USD |

- Immutable sealed record; zero is valid.
- Reject negative amounts, fractional cents, unsupported currency, and overflow; never silently round at construction.
- Add and compare only like currencies. Subtraction is valid only if the result is nonnegative.
- Equality includes amount and currency. Never use binary floating point for money.
- General-purpose multiplication and division are deferred until investment arithmetic contracts are specified.

### 2.3 AccountBalance

**Responsibility:** Represent a signed account position.

| Property | Type | Rule |
|---|---|---|
| Amount | decimal | Signed, at most two decimal places |
| Currency | CurrencyCode | Supported currency |

- Immutable sealed record; positive, zero, and negative values are valid.
- Increase/decrease operations accept `Money` and preserve currency compatibility.
- AccountBalance does not contain AccountType or AccountBalanceType and does not calculate net worth.
- The same balance arithmetic applies to asset and liability accounts.

### 2.4 Exact range and persistence boundary (CR-001)

- Money must fit the **nonnegative** range of a signed 64-bit integer number of cents: `0` through `9,223,372,036,854,775,807` cents.
- AccountBalance must fit the full signed 64-bit cent range: `-9,223,372,036,854,775,808` through `9,223,372,036,854,775,807` cents.
- Intermediate arithmetic may use decimal precision; final domain values must fit their permitted ranges.
- Overflow is an explicit failure, never clamped or truncated.
- Infrastructure converts monetary values to/from exact integer cents and preserves currency identity. Domain value objects contain no SQLite-specific operations.
- Calculated balances are not independently authoritative persisted totals.

**Verification:** zero, positive/negative boundaries, fractional cents, currency mismatch, arithmetic overflow, equality, exact round-trip conversion.

## 3. DESIGN-002-B: Identities and foundational accounts

### 3.1 Strongly typed identities

- Persistent entities use immutable GUID-backed, type-specific identifiers, represented as validated readonly record structs.
- Empty GUIDs and default struct identifiers are invalid at entity and persistence boundaries.
- Identity is stable; equality requires matching identifier type and value.
- Creation and reconstruction preserve identity without database dependencies.
- Avoid a speculative generic identifier framework.

**Initial identifier inventory:** `AccountId`, `TransactionId`, `FinancialEventId`, `FinancialComponentId`, `CategoryId`, `BudgetId`, `SecurityId`, `InvestmentHoldingId`, `InvestmentActivityId`, `PhysicalAssetId`, `ReconciliationSessionId`, `InstitutionId`, `OwnerId`, `ImportBatchId`, and `TransactionRevisionId`. Valuation and reconciliation child identities are addressed in Sections 6 and 8.

### 3.2 Account

**Responsibility:** Stable account identity, configuration, classification, opening position, ownership/institution associations, lifecycle, and revision. Account does not own all its transactions or holdings.

| Property | Type | Change policy |
|---|---|---|
| Id | AccountId | Immutable |
| Name | string | Editable, validated |
| AccountType | AccountType | Controlled |
| BalanceType | AccountBalanceType | Controlled |
| Currency | CurrencyCode | Immutable initially |
| OpeningBalance | AccountBalance | Controlled correction |
| OpeningDate | DateOnly | Controlled correction |
| LifecycleStatus | AccountLifecycleStatus | Validated transition |
| Description | string? | Editable |
| InstitutionId | InstitutionId? | Historical association applies |
| Revision | long | System-controlled concurrency |

**Proposed AccountType values:** Checking, Savings, MoneyMarket, Brokerage, Retirement401k, IRA, CreditCard, Mortgage, Loan, OtherAsset, OtherLiability.

**AccountBalanceType:** Asset or Liability, independent of product type. Net worth adds signed asset balances and subtracts signed liability balances. Classification changes require strict validation, especially after financial activity exists.

**Lifecycle:** Active, Inactive, Closed. Closing preserves records and identity; controlled reopening is allowed. Closed accounts remain reportable and ordinarily are hidden from current lists. A nonzero balance at closure produces a warning, not a fabricated adjustment. Ordinary activity on closed accounts requires reopening; authorized historical corrections remain possible.

**Opening convention:** OpeningBalance is the position at the **beginning** of OpeningDate, before transactions dated that day. Transactions before OpeningDate are not counted again. Changing opening position requires impact evaluation, especially for reconciliations.

**Balance authority:** OpeningBalance + active transaction increases − active transaction decreases, through the as-of date. Institution-reported balances are comparison references. Investment account valuation separately combines nonoverlapping cash and holdings.

### 3.3 Ownership and institution history

- Stable `OwnerId` identifies financial owners, not application logins.
- Accounts have at least one owner throughout their tracked period; associations carry EffectiveFrom and optional EffectiveThrough.
- Ownership, account management, and report inclusion are distinct.
- Joint accounts have one account identity and are counted once in consolidated household net worth.
- **CR-006:** Each applicable owner may see a joint account in an owner-specific report, explicitly labeled joint. Do not imply exclusive ownership or automatically split its value by percentage.
- Institution associations are effective-dated; changing a mortgage servicer does not change the underlying AccountId or erase history.
- Account configuration changes use revision-based optimistic concurrency and preserve significant historical changes.
- Accounts with dependent financial history are not physically deleted through ordinary user operations.

## 4. DESIGN-002-C: Transactions and Financial Events

### 4.1 FinancialEvent

**Responsibility:** Lightweight persisted coordination identity for related account transactions and investment activities, not a source of financial value.

| Property | Type |
|---|---|
| Id | FinancialEventId |
| Kind | FinancialEventKind |
| Status | FinancialEventStatus |
| Description | string? |
| Revision | long |

`FinancialEventKind`: Ordinary, Transfer, Investment, LiabilityPayment, Adjustment.

`FinancialEventStatus`: Active, Pending, Voided.

Every new AccountTransaction and InvestmentActivity belongs to exactly one event. Pending events may contain financially effective active transactions. Event status alone does not determine financial inclusion. Related records are validated across aggregates, with optimistic concurrency and atomic persistence.

### 4.2 AccountTransaction

**Responsibility:** One authoritative account movement.

| Property | Type |
|---|---|
| Id | TransactionId |
| AccountId | AccountId |
| FinancialEventId | FinancialEventId |
| TransactionDate | DateOnly |
| PostingDate | DateOnly? |
| Amount | Money |
| AccountMovementDirection | Increase / Decrease |
| TransactionKind | See below |
| Description | string? |
| ReferenceNumber | string? |
| LifecycleStatus | Active / Voided |
| Revision | long |
| Components | Read-only collection of FinancialComponent |

`TransactionKind`: Income, Expense, Transfer, InvestmentPurchase, InvestmentSale, InvestmentIncome, Adjustment, Composite.

- A transaction owns **at least one** component, and its Amount equals the exact sum of component amounts and currencies.
- TransactionDate determines budget period; PostingDate is separately retained when available.
- ReferenceNumber is optional text, preserves leading zeros, and is not unique; imported originals remain in provenance.
- Voided records do not contribute to active calculations, but remain auditable. Corrections preserve identity and produce immutable before/after history.
- Components are externally read-only and changed through validated transaction operations.

### 4.3 FinancialComponent

**Responsibility:** Economic interpretation of part or all of an AccountTransaction, not an independent account movement.

| Property | Type |
|---|---|
| Id | FinancialComponentId |
| Amount | Money |
| Kind | ComponentKind |
| Direction | ComponentDirection |
| CategoryId | CategoryId? |
| Description | string? |

`ComponentKind` has **exactly six initial values**: Income, Expense, Transfer, LiabilityPrincipal, Escrow, InvestmentPrincipal.

`ComponentDirection` is Increase or Decrease, describing the economic quantity, independently of AccountMovementDirection:

| Kind | Increase | Decrease | Ordinary budget effect |
|---|---|---|---|
| Income | Recognize income | Reverse income | Income only |
| Expense | Recognize expense | Reverse expense | Expense only |
| Transfer | Receive value | Send value | None |
| LiabilityPrincipal | Increase principal owed | Reduce principal owed | None |
| Escrow | Increase escrow | Reduce escrow | None automatically |
| InvestmentPrincipal | Acquire value | Dispose of value | None |

Income/Expense require a compatible category or explicit Uncategorized treatment. Transfer, liability, escrow, and investment principal context is validated across aggregates.

**CR-002:** `RelatedAccountId` is **not** part of the component contract. Cross-aggregate associations are expressed through FinancialEvent membership and explicit relationship records/contracts defined later. FinancialComponent remains an owned child, not an independent aggregate.

### 4.4 Compatibility and Composite

- Ordinary Income/Expense/Transfer transactions use corresponding component treatments.
- InvestmentPurchase/Sale use InvestmentPrincipal, with fees separately represented where applicable; InvestmentIncome uses Income treatment.
- Adjustment requires an explicit documented financial purpose.
- Composite requires at least two distinct economic treatments. Splitting one Expense across categories does **not** make it Composite.
- Invalid kind/direction/context combinations are rejected, not silently reclassified. Exact cross-aggregate compatibility algorithms belong to DESIGN-005.

### 4.5 Linked event examples

**Ordinary grocery purchase:** Checking decreases $125; Expense component increases $125; budget expense is $125.

**Grocery refund:** Account increases $25; Expense component decreases $25; expense actual reverses $25.

**Checking-to-savings transfer:** Checking decreases $500 with Transfer/Decrease; savings increases $500 with Transfer/Increase. Both share one event; budget and consolidated net-worth impact are zero.

**Credit card payment (CR-003):** Checking transaction **decreases** $750 with Transfer/Decrease; card liability transaction **decreases** $750 with Transfer/Increase. Both share one event. Neither is an expense; original card purchases remain the expense source.

**Mortgage payment:** A $1,600 checking movement may classify $800 LiabilityPrincipal/Decrease, $600 Expense/Increase, and $200 Escrow/Increase. Associated liability/escrow records must not duplicate effects.

**Investment sale and fee:** $1,000 gross cash increase and $5 fee decrease are separate AccountTransactions sharing an event; the $995 net display is calculated, not authoritative.

**Pending imported transfer:** An unmatched active movement may remain in a Pending event without fabricating a counterpart.

### 4.6 Corrections, audit, and reconciliation protection

- Stable TransactionId; sequential revisions; immutable complete before/after snapshots, timestamp, reason, and relevant event identity.
- Audited void/restore instead of ordinary deletion; restoration revalidates invariants.
- Significant edits to amount, account, date, direction, kind, components, links, and deletion state are traceable.
- Reconciled changes require impact evaluation, acknowledgment, and reopening/invalidation where necessary.
- User acknowledgment and final execution are separate; final execution reloads and revalidates.
- Related changes and audit records commit atomically. Stale revisions are rejected.

## 5. DESIGN-002-D: Supporting financial entities

### 5.1 Categories

`Category`: CategoryId, Name, ParentCategoryId?, CategoryType (Income, Expense, NonBudget), Status (Active, Inactive), Revision.

- Stable identity, nonempty names, no self-parenting or hierarchy cycles, compatible parent/child types.
- Rename, move, deactivate, reactivate without deleting historical associations.
- Effective-dated category relationships preserve historical hierarchy.
- **CR-005:** Every published budget version retains the hierarchy applicable when that version became effective. Historical budget reports use the hierarchy associated with the selected version; current navigation may use the latest hierarchy.

### 5.2 Budgets and allocations

`Budget`: BudgetId, BudgetYear, Version, EffectiveDate, Status (Draft, Active, Superseded), owned allocations.

`BudgetAllocation`: CategoryId, annual Money amount, twelve monthly Money amounts.

- One calendar year per budget; published versions immutable; revisions preserve original and prior versions.
- Editable planned allocations belong only to leaf categories. Parent totals are derived from descendants.
- Twelve monthly allocations sum **exactly** to annual amount.
- Actuals derive only from eligible active FinancialComponents, never from budget version or import source.
- Transfers, credit card payments, investment principal, liability principal, and escrow do not automatically create ordinary expense actuals.
- No automatic annual carryforward; reports identify the budget version and historical hierarchy.

### 5.3 Securities and holdings

`Security`: SecurityId, Name, optional Symbol, SecurityType, PriceConvention, CurrencyCode, Revision.

Proposed SecurityType: Stock, ETF, MutualFund, Bond, Treasury, MoneyMarketFund, Other.

Approved PriceConvention: PerUnit or PercentOfFaceValue.

`InvestmentHolding`: InvestmentHoldingId, AccountId, SecurityId, optional bucket assignment, Status (Active, Closed), Revision.

- Security identity is account-independent; bucket assignment belongs to holding or eligible account balance, **not** Security.
- Holding quantity is derived from active InvestmentActivities, not an independently editable stored total.
- Short positions are outside initial scope; closed holdings preserve history.
- One security can be assigned to different buckets in different accounts.

### 5.4 Investment activity and security valuation

`InvestmentActivity`: InvestmentActivityId, InvestmentHoldingId, FinancialEventId, ActivityDate, InvestmentActivityKind, SecurityQuantity, explicit QuantityDirection, Revision.

Activity kinds: Purchase, Sale, Reinvestment, TransferIn, TransferOut, QuantityAdjustment.

- Activity quantities are nonnegative; derived holding quantity cannot be negative.
- Purchase/sale cash and quantity changes are atomic. Reinvestment recognizes income and acquisition without duplicate cash. In-kind transfers preserve consolidated quantity.

`SecurityValuation`: stable identity, SecurityId, EffectiveDate, UnitPrice, Source, RecordedAt.

- Preserve history; as-of reports use latest valuation effective on or before report date.
- Future values cannot be used earlier. Missing valuations mark reports incomplete; stale valuations are flagged.
- PriceConvention determines valuation arithmetic. Valuation effective date differs from recording timestamp.

### 5.5 Physical assets and valuations

`PhysicalAsset`: PhysicalAssetId, Name, PhysicalAssetType (RealEstate, PreciousMetal, Other), owner associations, Status, Revision.

`PhysicalAssetValuation`: stable identity, PhysicalAssetId, EffectiveDate, Money Value, Source, RecordedAt.

- Physical assets are separate from financial accounts, can contribute to net worth, and are excluded from investment buckets by default.
- Preserve effective-dated valuations and historical identity after disposal/deactivation.
- Precious metals require a separate quantity × manually entered unit-price valuation contract; do not force all physical assets into one valuation representation.

### 5.6 Investment buckets

Bucket 1: one year or less; Bucket 2: over one through five years; Bucket 3: over five years. Also distinguish **Unallocated** and **Excluded**.

- At most one bucket per eligible holding; bank balances may participate without artificial holdings.
- Bucket participation, asset classification, and net-worth participation are independent.
- Excluded assets are outside allocation denominators; unallocated assets remain visible.
- Historical assignment changes are traceable. Assignment is a small immutable value object rather than a standalone aggregate.
- Sweep money-market holdings are counted as holdings and **not** again as brokerage cash.

### 5.7 Reconciliation

`ReconciliationSession`: ReconciliationSessionId, AccountId, StatementStartDate, StatementEndDate, StatementEndingBalance, Status, Revision.

Statuses: InProgress, Completed, Reopened, Abandoned.

- A session belongs to one account. Completion requires zero statement difference, valid membership, and atomic persistence.
- One statement entry may match multiple related gross account movements, using account-specific net effect.
- Transactions cannot belong to multiple completed reconciliations for the same account.
- Abandoned sessions do not establish verified balances. Reconciled corrections require acknowledgment and controlled reopening/invalidation.
- **CR-007:** Distinguish current transaction clearance status (Uncleared/Cleared/Reconciled), explicit reconciliation membership, and immutable completed verification snapshots. Reopening never erases prior completed evidence.
- ReconciliationEntry and ReconciliationRevision are session-owned children. Downstream invalidation and matching algorithms belong to DESIGN-006.

## 6. DESIGN-002-E: Supporting contracts and cross-domain invariants

### 6.1 Aggregate boundaries

| Aggregate root | Owns | References |
|---|---|---|
| Account | Configuration and lifecycle | Owners, institutions |
| FinancialEvent | Event identity, kind, status | Related record identities |
| AccountTransaction | FinancialComponents | Account, event, categories |
| Category | Identity and local configuration | Parent |
| Budget | Allocations | Categories |
| Security | Instrument metadata | None required |
| InvestmentHolding | Holding identity and assignment | Account, security |
| InvestmentActivity | Quantity movement | Holding, event |
| PhysicalAsset | Identity and configuration | Owners |
| ReconciliationSession | Membership and revisions | Account, transactions |

Aggregate references use stable IDs. Cross-aggregate validators receive explicit records; they do not query SQLite or WPF. Avoid gratuitous interfaces and a giant FinancialEvent aggregate.

### 6.2 Authoritative source map

| Quantity | Authority |
|---|---|
| Transaction-based account balance | Opening position + active AccountTransactions |
| Account movement | AccountTransaction |
| Economic classification | FinancialComponent |
| Planned budget | BudgetAllocation |
| Actual budget | Eligible active FinancialComponents |
| Parent budget totals | Descendant leaf allocations/actuals |
| Holding quantity | Active InvestmentActivities |
| Security price | Applicable SecurityValuation |
| Physical asset value | Applicable PhysicalAssetValuation |
| Investment account value | Nonoverlapping holdings + cash |
| Net worth | Eligible asset values − liability values |
| Reconciliation verification | Completed session history |
| Bucket assignment | Holding or eligible account-balance assignment |

No derived total is an independently authoritative competing record. FinancialEvent, components, valuations, and bucket assignments must not create duplicate account movements or values.

### 6.3 Mandatory invariants

1. Account balances use active transactions and explicit movement directions, with opening-date semantics.
2. Budget actuals use active Income/Expense components and component directions; Uncategorized remains visible.
3. Internal transfers have consistent linked movements, no ordinary budget effect, and no consolidated net-worth effect by themselves.
4. Credit card payments reduce liability and cash without re-expensing purchases.
5. Liability principal, escrow, and investment principal are not automatically ordinary expenses.
6. Investment purchases/sales coordinate cash and quantity; reinvestments and in-kind transfers avoid duplicated effects.
7. Holdings and sweep positions never overlap with separate cash representations.
8. As-of reports use eligible historical valuations and identify incomplete or stale data.
9. Jointly owned accounts count once in consolidated household reports.
10. Category moves, budget revisions, ownership/institution changes, corrections, and reconciliations preserve history.
11. All financial writes involving related records and audit history are atomic.
12. Manual and imported transactions obey identical domain rules; ambiguous duplicate detection requires review.

### 6.4 Validation and persistence responsibilities

- **Entities/value objects:** Local invariants, identity, currency, precision, component sums, budget allocation totals.
- **Focused domain validators:** Category cycles; kind/context compatibility; transfer, liability, escrow, investment, sweep, and reconciliation consistency.
- **Application workflows:** Use-case coordination, impact evaluation, acknowledgment, reload/revalidation, and explicit outcomes.
- **Infrastructure:** Parameterized SQLite persistence, Unit of Work, optimistic concurrency, immutable audit storage, migrations, and atomic commit/rollback.
- **WPF:** Interaction, status, feedback, and display only.

A correction result distinguishes success, validation error, business conflict, concurrency conflict, required reconciliation acknowledgment, cancellation where relevant, and infrastructure failure. Never report success before commit.

### 6.5 Atomic operations

Atomic boundaries include manual transfers, card payments, purchases/sales, reinvestments, linked corrections, void/restore, reconciliation completion, and audit recording. User acknowledgment occurs **before** the final database transaction; final execution reloads and revalidates current revisions and invariants.

## 7. Consistency Amendment 001: approved resolutions

All eight findings below were approved by the project owner. Their resolution text is incorporated in the preceding sections and takes precedence over conflicting earlier draft language.

| Finding | Severity | Approved resolution |
|---|---|---|
| CR-001 | High | Define exact signed 64-bit-cent ranges, intermediate arithmetic, and overflow failure |
| CR-002 | High | Remove RelatedAccountId from FinancialComponent; use event and explicit cross-aggregate relationships |
| CR-003 | High | Specify both credit-card-payment Transfer components and directions |
| CR-004 | High | Require investment-event validation of cash, quantity, sweep representation, and nonoverlap |
| CR-005 | Medium | Bind published budget versions to applicable historical category hierarchy |
| CR-006 | Medium | Show joint accounts in each applicable owner view, label joint, never automatically divide; consolidate once |
| CR-007 | Medium | Separate clearance, statement membership, and immutable completed reconciliation snapshots |
| CR-008 | Medium | Classify supporting records as independent entities, aggregate-owned children, or value/association records |

### 7.1 Supporting record identity policy (CR-008)

- **Independent stable entities:** SecurityValuation and PhysicalAssetValuation.
- **Aggregate-owned children:** ReconciliationEntry and ReconciliationRevision have stable identity when independently referenced or audited.
- **Value/association records:** BudgetAllocation and effective-dated category, ownership, and institution relationships may use composite identity when appropriate.
- Final primary keys, foreign keys, indexes, and mapping are DESIGN-003 responsibilities.

## 8. Design verification inventory

The following scenarios must be traceable to later automated tests. They are not assertions that tests already exist.

### 8.1 Values and accounts

- Money zero, invalid negative, fractional cent, mismatch, overflow, exact cent conversion.
- Signed balances cross zero; credit card liability uses the same balance arithmetic.
- Invalid/default GUID rejected; account identity persists through servicer changes and reopening.
- Opening-day transaction inclusion, historical correction, and closed-account history.
- Joint ownership shown correctly in owner and household views.

### 8.2 Transactions and events

- Ordinary expense, refund, split expense, and exact component sum.
- Checking-to-savings transfer with zero consolidated impact.
- Credit card purchase and linked payment with exactly one expense recognition.
- Mortgage payment split among principal, interest, and escrow.
- Investment purchase, sale with gross fee movements, reinvestment, and pending imported transfer.
- Invalid kind/context, inconsistent event membership, void/restore, reconciled correction, stale revision, and atomic rollback.
- Legitimate same-day/same-amount checks with distinct reference numbers survive review.

### 8.3 Supporting entities

- Category rename/move, cycle rejection, historical hierarchy and version comparisons.
- Annual budget revision, twelve-month sum, parent rollup, refund reversal, no carryforward.
- Investment quantity changes, oversell rejection, Treasury percent-of-face valuation, stale/missing valuation.
- Different bucket assignments for the same security in different accounts; sweep cash counted once.
- Precious-metal quantity × price; historical home valuation; missing valuation completeness.
- Reconciliation zero/nonzero difference, gross statement matching, immutable snapshot and reopening.

### 8.4 Cross-domain integrity

- Linked transfers and credit card payments never double-count spending or net worth.
- Investment activity and cash movements commit together or not at all.
- Historical corrections recalculate derived reports without overwriting original audit history.
- Reconciliation impact acknowledgment precedes final transaction and revalidation.

## 9. Dependencies and deferred design work

| Assignment | Remaining responsibility |
|---|---|
| DESIGN-003 | Final SQLite DDL, table relationships, constraints, keys, indexes, migration design |
| DESIGN-004 | Repository interfaces, Unit of Work contracts, transaction ownership |
| DESIGN-005 | Exact cross-aggregate validation algorithms and association structures, including sweep/liability/escrow |
| DESIGN-006 | Statement matching and downstream reconciliation invalidation |
| DESIGN-007 | Import batch/provenance schema, duplicate criteria, reference-number matching |

Exact algorithms and persistence mechanisms are not invented by this document. A later design that conflicts with these approved contracts requires a controlled amendment.

## 10. Closure review and approval record

**Review outcome:** Sections A–E and CR-001 through CR-008 have been approved in the design discussion. The consolidated specification preserves the approved authority and explicitly identifies deferred work. Final repository integration and formal DESIGN-002 closure approval have **not** been recorded here.

| Closure criterion | Status |
|---|---|
| A–E specifications approved | Complete |
| Eight consistency resolutions approved | Complete |
| Approved resolutions incorporated into consolidated text | Complete in this document |
| Aggregate authority and validation boundaries documented | Complete at contract level |
| DESIGN-003 prerequisites and deferrals identified | Complete at contract level |
| Authoritative repository copy committed | Not verified |
| Final DESIGN-002 closure approved | Pending |
| Financial-domain coding authorized | No |

### Proposed final approval statement

> I approve DESIGN-002, Domain Contracts, including DESIGN-002-A through DESIGN-002-E and Consistency Amendment 001, as the authoritative detailed-domain-contract baseline for Financial Tracker 1.0. The approved responsibilities, relationships, financial invariants, and calculation rules are binding on subsequent design and implementation. DESIGN-002 may close after incorporation into authoritative project documentation. DESIGN-003 Database Schema may begin as a design assignment. This approval does not authorize financial-domain coding.

**Decision:** Pending final project-owner approval.  
**Approval date:** Pending.  
**Approval authority:** Project Owner.

## 11. Change control

Changes to approved domain contracts require documented rationale, affected requirement identifiers, consequences, and project-owner approval. No coding agent may introduce an unapproved domain design, framework, or unrelated refactor. Documentation and tests must accompany future implementation increments under SES-001.

---

*End of DESIGN-002 consolidated domain-contract specification.*
