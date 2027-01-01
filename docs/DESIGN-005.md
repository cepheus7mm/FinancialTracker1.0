# Financial Tracker 1.0
# DESIGN-005: Financial-Event Validation

| Field | Value |
|---|---|
| Document ID | DESIGN-005 |
| Version | 1.0 consolidated design draft |
| Status | Complete draft for integrated approval |
| Date | January 1, 2027 |
| Authority | Project Owner |
| Baselines | Conceptual Design; HLD-001 v2.1; DESIGN-002; DESIGN-003; DESIGN-004; IMP-001; SES-001 |
| Implementation authorized | **No** |

## 1. Purpose and authority

Define deterministic **cross-aggregate validation** for financial events involving account movements, components, investments, liabilities, escrow, transfers, corrections and linked records. The purpose is to preserve financial meaning without implementing a full double-entry ledger. This is a **design specification**, not executable C# or permission to code.

**Precedence:** approved DESIGN-002 contracts and the conceptual/HLD requirements control. DESIGN-003 and DESIGN-004 are proposed storage and repository designs. Any mismatch is logged as an amendment rather than silently changing a domain contract. DESIGN-006 owns reconciliation matching/invalidation; DESIGN-007 owns import duplicate matching.

## 2. Approved invariants inherited from DESIGN-002

1. Every AccountTransaction belongs to exactly one Account and one persisted FinancialEvent; every InvestmentActivity belongs to one FinancialEvent.
2. Each AccountTransaction owns **one or more** FinancialComponents; component amounts are nonnegative Money and sum **exactly** to transaction Amount, in the same currency.
3. AccountMovementDirection (Increase/Decrease) affects an account balance; ComponentDirection (Increase/Decrease) describes the economic treatment. They are independent concepts.
4. ComponentKind has exactly six initial values: `Income`, `Expense`, `Transfer`, `LiabilityPrincipal`, `Escrow`, `InvestmentPrincipal`.
5. TransactionKind is `Income`, `Expense`, `Transfer`, `InvestmentPurchase`, `InvestmentSale`, `InvestmentIncome`, `Adjustment`, or `Composite`. Multiple expense categories alone do **not** make a transaction Composite.
6. EventKind is `Ordinary`, `Transfer`, `Investment`, `LiabilityPayment`, `Adjustment`; EventStatus is `Active`, `Pending`, `Voided`. Event status **alone** does not determine financial inclusion.
7. Active transaction movements affect transaction-derived balances. Eligible active Income/Expense components determine budget actuals; Transfer, LiabilityPrincipal, Escrow and InvestmentPrincipal do not automatically create ordinary expense actuals.
8. Credit-card payments are linked movements and never duplicate the original purchase expense. An investment account is valued from nonoverlapping holdings and cash, not an added reported account total.
9. Related changes and audit evidence commit atomically; stale revisions are rejected. Reconciled changes require impact evaluation and acknowledgment.
10. A pending imported transfer may contain a financially effective movement without a fabricated counterpart. No incomplete event may be mislabeled completed.

## 3. Validation architecture and boundaries

**Local entity validation:** GUID identity, amount/currency/precision, lifecycle, component sum, revision, valid enum, category presence or explicit Uncategorized, and local kind consistency.

**Cross-aggregate domain validators:** receive an explicit immutable **EventValidationContext** containing the event, affected transactions and components, accounts, relevant investment activities/holdings, necessary relationship records, and historical state. Validators do not query SQLite or depend on WPF. They return a structured list of findings, not exceptions for expected business-rule failures.

**Application use case:** loads all required records through repositories, invokes local and cross-aggregate validators, evaluates reconciliation impact, obtains acknowledgment outside a write transaction if needed, reloads and revalidates, and commits all related writes plus audit atomically through one Unit of Work.

**Infrastructure:** enforces keys, checks, revision updates and transaction atomicity; it does not infer economic meaning from SQL joins. UI presents findings and decisions but cannot override invariants.

### 3.1 Proposed contracts (conceptual, not production code)

- `EventValidationContext`: event identity/kind/status, proposed active and voided transaction snapshots, account classification/currency, related investment activities and holding/security identities, relevant liability/escrow associations, current revisions, and operation intent.
- `EventValidationResult`: `IsValid`, ordered `ValidationFinding` values with stable rule ID, severity (`Error`, `ReviewRequired`, `Warning`), affected IDs, and user-safe explanation.
- `IFinancialEventValidator`: validate complete event context with no persistence calls.
- Focused validators: `TransactionComponentValidator`, `TransferEventValidator`, `LiabilityPaymentValidator`, `InvestmentEventValidator`, `EscrowAssociationValidator`, `EventLifecycleValidator`.
- A coordinator invokes only validators applicable to the event. Avoid a giant validator with knowledge of every workflow.

**Failure policy:** Error prevents commit; ReviewRequired requires an explicit approved workflow (for example an unmatched imported transfer) and must never be silently accepted as a completed event; Warning permits commit only where the approved domain rules allow it. Findings must be deterministic for identical input.

## 4. Core validation algorithm

For a proposed create, correction, void or restore:

1. Confirm the event ID and all referenced aggregate IDs exist, are valid, and match the intended operation.
2. Confirm all active transaction records reference the same event identity where required; prevent unrelated event records from being silently linked.
3. Validate each transaction's account, currency, lifecycle, transaction date, amount, movement direction and exact component sum.
4. Validate each component's kind, direction, category compatibility and nonnegative magnitude; preserve explicit Uncategorized handling.
5. Validate TransactionKind versus component treatment and EventKind versus membership. An ordinary split expense remains Expense; Composite requires at least two distinct economic treatments.
6. Dispatch specialized transfer, liability/escrow, investment and adjustment validators based on actual treatments and event purpose.
7. Calculate the event's proposed **account-specific** movement effects and **economic** component effects separately. Never infer budget expense from account movement alone.
8. Evaluate linked changes, pending/voided status and restoration rules; determine affected reconciliations without deciding DESIGN-006's downstream algorithm.
9. Check expected revisions for all mutated roots and revalidate after any user acknowledgment.
10. Persist all mutations and immutable audit records in one Unit of Work. Report success only after confirmed commit; uncertain commit outcome requires read-back verification, not blind retry.

The validator is not a general ledger and does not demand every ordinary expense have an offsetting Financial Tracker account. Cross-account balancing applies only where the **specific completed event contract** requires it.

## 5. Component and transaction compatibility

| TransactionKind | Required or permitted economic treatment | Validation rule |
|---|---|---|
| Income | Income | Income component direction determines recognition/reversal; compatible income category or Uncategorized |
| Expense | Expense | Expense component direction determines recognition/reversal; splits across expense categories remain Expense |
| Transfer | Transfer | No ordinary income/expense effect; counterpart required for **completed internal transfer** |
| InvestmentPurchase | InvestmentPrincipal, separately recorded fee Expense when applicable | Linked activity must increase quantity and coordinate cash movement |
| InvestmentSale | InvestmentPrincipal, separately recorded fee Expense when applicable | Linked activity must decrease quantity; gross proceeds and fee are separate account transactions |
| InvestmentIncome | Income | Recognize income once; reinvestment requires separate acquisition effect without duplicated cash |
| Adjustment | Explicit documented treatment | Do not silently classify unknown differences as income or expense |
| Composite | At least two distinct economic treatments | Category splits of one treatment do not qualify |

**Important:** This table is a **default compatibility matrix**, not permission to reinterpret DESIGN-002's gross movement examples. Some investment and liability events contain multiple AccountTransactions of different kinds under one event. Cross-aggregate context, not EventKind alone, determines valid combinations. No hidden category conversion is permitted.

### 5.1 Component direction semantics

| ComponentKind | Increase | Decrease | Ordinary budget impact |
|---|---|---|---|
| Income | Recognize income | Reverse income | Income only |
| Expense | Recognize expense | Reverse expense | Expense only |
| Transfer | Receive value | Send value | None |
| LiabilityPrincipal | Increase principal owed | Reduce principal owed | None |
| Escrow | Increase escrow | Reduce escrow | None automatically |
| InvestmentPrincipal | Acquire value | Dispose of value | None |

A checking withdrawal can be `AccountMovementDirection=Decrease` while its Expense component has `ComponentDirection=Increase`. A credit-card liability payment can have `AccountMovementDirection=Decrease` while its Transfer component has `ComponentDirection=Increase`. Never collapse the two directions into one signed amount.

## 6. Internal transfer validator (FIN-004)

**Completed manual transfer:**

1. Both source and destination AccountIds exist and are distinct, and their currencies match (USD initially).
2. One event links exactly the intended source and destination transfer movements. Source account movement is Decrease; destination movement is Increase.
3. Both transactions use Transfer treatment: source Transfer/Decrease, destination Transfer/Increase. Transfer magnitudes agree exactly.
4. Neither transfer component contributes to income/expense actuals; the pair has zero consolidated net-worth effect by itself.
5. Both transactions, their components and the event are inserted/updated atomically.
6. A correction or reversal preserves paired consistency; one-sided voiding of a completed transfer is rejected unless the entire event is transitioned through an approved correction/reversal workflow.

**Pending imported transfer:** one active source movement may be stored under a `Pending` event. It changes the recorded source account balance but is **not** a completed transfer; counterpart creation is prohibited until the matching or explicit review workflow authorizes it. The event must remain visible as unresolved. DESIGN-007 determines candidate matching and user decisions. Reporting must not assume a missing counterpart has zero consolidated impact.

**Example:** Checking −$500 and Savings +$500 share one Transfer event. Expense actual $0; consolidated asset change $0.

## 7. Credit-card and liability-payment validator

**Credit-card payment (DESIGN-002 CR-003):**

- Checking account movement: **Decrease** $750, Transfer component **Decrease** $750.
- Credit-card liability account movement: **Decrease** $750, Transfer component **Increase** $750.
- Same FinancialEventId; both AccountIds must exist; account balance types and currencies must be compatible; amounts equal.
- No payment component is an Expense. The original card purchase remains the source of spending actuals.
- Cash decreases and liability decreases by the same magnitude, leaving consolidated net worth unchanged by the payment itself.
- Any one-sided correction/void of a completed payment is invalid without coordinated linked correction.

**Other liability payments:** validate each economic component independently. A checking payment may contain principal reduction, interest expense and escrow increase. The principal portion is not an expense. Related mortgage/loan account movements and escrow representation must not duplicate the same economic effect.

**Boundary:** a mortgage-servicer change must not create a new underlying obligation or erase history. A payment to an external party is classified by purpose; it is not automatically an Expense.

## 8. Escrow and liability association contract

The approved FinancialComponent does **not** contain `RelatedAccountId` (CR-002). For events involving principal/escrow, DESIGN-005 proposes explicit event-level association records that identify the affected obligation and, when modeled, the escrow asset/account. These are **association records**, not independent account movements.

### Proposed association shapes (subject to DESIGN-003 amendment)

- `LiabilityEventAssociation`: `FinancialEventId`, `LiabilityAccountId`, role (`PrincipalIncrease`/`PrincipalReduction`), optional linked `TransactionId` and `FinancialComponentId`.
- `EscrowEventAssociation`: `FinancialEventId`, escrow representation identity (an eligible AccountId or separately approved escrow-position identity), role (`EscrowIncrease`/`EscrowDecrease`), optional linked component identity.

**Required rules:**

1. Referenced liability account has liability balance type and belongs to the relevant event context.
2. Principal components and linked liability movements express **one** principal change, not two independent value changes.
3. Escrow contribution is an asset movement or position change, not automatically an ordinary expense. The same escrow value cannot be counted both as a bank account and separate asset position.
4. If escrow is later disbursed for taxes or insurance, the ordinary expense is recognized according to its actual financial treatment, not again when money was initially set aside.
5. Unmodeled escrow details must be shown as incomplete or review-needed, never silently invented.
6. All associations and affected records are written atomically.

**Schema impact:** DESIGN-003 currently does not define these association tables. Their exact FK design and the escrow representation must be incorporated through a controlled DESIGN-003 amendment **before** mortgage/escrow implementation. This document does not authorize creating speculative escrow balances.

## 9. Investment-event validator (DESIGN-002 CR-004)

**Common checks:** referenced holding exists and belongs to an eligible investment account; SecurityId is stable; quantity is nonnegative and precisely represented; activity date and event identity are valid; resulting derived holding quantity cannot be negative (shorts deferred). Price convention and valuation precision are governed by the separately approved investment arithmetic contract. Account cash, sweep holdings and reported account totals must not overlap.

| Activity | Required validation |
|---|---|
| OpeningPosition | Establish dated initial quantity without fabricating historical cash purchase; avoid double-counting subsequent activity |
| Purchase | Quantity increases; linked acquisition/principal cash movement and any separate fees are consistent and atomic |
| Sale | Quantity decreases, cannot oversell; gross proceeds and fees are distinct AccountTransactions; UI net is derived |
| Reinvestment | Income recognized once and acquisition recorded; no duplicated external cash inflow/outflow |
| TransferIn / TransferOut | Paired in-kind movements preserve consolidated security quantity; any pending unmatched side remains explicitly unresolved |
| QuantityAdjustment | Explicit documented reason, audited correction and no fabricated cash effect |

**Cash and price rules:** investment principal is not ordinary income/expense. A fee may be an Expense component where classified. Valuation uses latest eligible price effective on or before as-of date; missing/stale values are flagged. A money-market sweep position represented as a holding is **not** counted again as uninvested brokerage cash. Same Security in two accounts can have different bucket assignments.

**Boundary:** detailed quantity/price scale, percent-of-face Treasury calculation and exact rounding are not approved by DESIGN-003; validation must reject unsupported precision rather than invent a conversion. Cost basis, tax lots and gains analytics remain deferred.

## 10. Event lifecycle and corrections

| Transition | Rule |
|---|---|
| New → Active | All required completed-event invariants satisfied |
| New → Pending | Explicit unresolved context; preserve actual active movements without fabricating counterpart |
| Pending → Active | Resolve counterpart/associations, validate complete event, commit atomically |
| Active → Voided | Coordinated void/reversal across related records; retain immutable history |
| Voided → Active | Authorized restoration, revalidate current state and dependent records |

**EventStatus is not a blanket inclusion switch.** An active transaction in a Pending event can affect balances; a Voided AccountTransaction does not. A Voided event cannot be used to silently hide still-active movements: such inconsistent states are validation errors requiring controlled resolution.

Corrections preserve stable IDs, sequential revisions, complete before/after snapshots, timestamp and reason where applicable. Reconciled changes require impact evaluation, acknowledgment, reload and revalidation; DESIGN-006 specifies the reopening/invalidation algorithm. If a transaction's event association changes, validate both old and new event contexts. Never delete an audit trail to make validation pass.

## 11. Failure outcomes and reporting

| Outcome | Meaning | Commit allowed? |
|---|---|---|
| Valid | All required invariants hold | Yes, after concurrency and persistence checks |
| ValidationError | Invalid components, directions, amounts, references or missing required records | No |
| BusinessConflict | Incompatible account, event, holding, lifecycle or linked effect | No |
| ReviewRequired | Pending imported counterpart or other approved unresolved state | Only through explicit pending/review workflow |
| ReconciliationAcknowledgmentRequired | Affected completed reconciliation needs acknowledgment | No, until acknowledged and revalidated |
| ConcurrencyConflict | Any expected revision is stale | No |
| InfrastructureFailure / CommitOutcomeUnknown | Persistence failure or uncertain commit | No success claim; verify before retry |

Findings include rule ID, affected event/transaction/component IDs and a concise user-safe message. Do not expose raw SQL or sensitive imported source data in routine logs.

## 12. Traceability and verification scenarios

| Scenario | Required assertions |
|---|---|
| Ordinary grocery expense | Checking −125; Expense/Increase 125; expense actual +125 |
| Grocery refund | Account +25; Expense/Decrease 25; expense actual −25 |
| Split expense | Components exactly sum to transaction; category split does not imply Composite |
| Internal transfer | Two linked movements, equal magnitude, no budget impact, zero consolidated effect |
| Pending imported transfer | One active movement allowed, Pending visible, no fabricated counterpart |
| Card purchase and payment | Purchase recognized once; linked payment changes cash and liability without additional expense |
| Mortgage payment | Principal, interest and escrow correctly distinguished; no duplicated principal/escrow |
| Investment purchase | Cash and activity quantity both commit; no ordinary principal expense |
| Investment sale with fee | Gross sale and fee separate; net display calculated; no oversell |
| Reinvestment | Income and acquisition recognized once, no duplicate cash |
| In-kind transfer | Quantity conserved across holdings; event linked atomically |
| Sweep holding | Cash-equivalent value counted once, not holding plus brokerage cash |
| Historical valuation | Never use a future-effective price; missing value marked incomplete |
| Correction/void/restore | Revision, audit, related event and reconciliation impact preserved |
| Failure on second write | Entire event rolls back, including audit and associations |
| Concurrent edit | Stale revision rejected; no partial write |

**Property-oriented cases:** every transaction's component sum equals its amount; completed internal transfer has equal paired magnitudes; all derived holdings remain nonnegative; active Expense/Income components alone drive ordinary budget actuals; a linked event cannot double-count its own cash or asset value.

**Integration tests:** execute against actual SQLite via DESIGN-004 Unit of Work; verify foreign keys, association persistence, rollback, immutable snapshots, revision conflicts, pending-to-completed transition and read-back after uncertain commit. Unit tests for validators must not require SQLite or WPF.

## 13. Dependencies, open design decisions and change control

| ID | Decision needed | Owner / consequence |
|---|---|---|
| EV-OPEN-01 | Exact escrow representation and association FKs | DESIGN-003 amendment before escrow coding |
| EV-OPEN-02 | Exact investment quantity/price scales and rounding | Investment value-object contract before investment coding |
| EV-OPEN-03 | Formal compatibility matrix for mixed investment/liability event subtypes | Resolve with relevant use cases before those workflows |
| EV-OPEN-04 | Reconciliation downstream invalidation | DESIGN-006 |
| EV-OPEN-05 | Imported counterpart/duplicate resolution and pending reporting | DESIGN-007 |
| EV-OPEN-06 | Cross-event adjustment and reversal association semantics | Separate approved amendment before complex reversals |

**No silent decisions:** if an implementation needs an association or treatment not specified here, stop and propose a focused amendment. Do not create a general ledger, new component kind, RelatedAccountId on components, independently authoritative derived totals or speculative domain service framework.

## 14. Acceptance and implementation gate

- [x] Event, transaction and component invariants documented.
- [x] Cross-aggregate validation pipeline and outcomes documented.
- [x] Completed and pending transfers distinguished.
- [x] Credit-card, liability, escrow and investment validation specified.
- [x] Lifecycle, correction, concurrency and atomicity rules specified.
- [x] Verification scenarios and traceability documented.
- [ ] Final integrated DESIGN-005 approval recorded by project owner.
- [ ] EV-OPEN dependencies resolved before affected implementation.
- [ ] DESIGN-003 association amendment approved before escrow implementation.
- [ ] DESIGN-006/007 algorithms integrated before related workflows.

**Proposed approval statement:** I approve DESIGN-005 as the cross-aggregate financial-event validation baseline for Financial Tracker 1.0, subject to its explicitly listed downstream design dependencies. Approval does not authorize financial-domain coding.

**Revision history:** v1.0, January 1, 2027: consolidated financial-event validation design.
