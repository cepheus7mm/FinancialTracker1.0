# Financial Tracker 1.0
# DESIGN-005: Financial-Event Validation

| Field | Value |
|---|---|
| Document ID | DESIGN-005 |
| Version | 1.1 integrated design draft |
| Status | Complete draft for integrated approval; AMD-P1-BLOCKERS-001 EVT, LIA and PREC content incorporated |
| Date | January 1, 2027 |
| Authority | Project Owner |
| Baselines | Conceptual Design; HLD-001 v2.1; DESIGN-002; DESIGN-003; DESIGN-004; IMP-001; SES-001; AMD-P1-BLOCKERS-001 |
| Amendment | AMD-P1-BLOCKERS-001 (approved January 1, 2027): EVT-001–008, LIA-001–007, PREC-004–010 validation; Pending exception (EVT-004) preserved |
| Implementation authorized | **No** |

## 1. Purpose and authority

Define deterministic **cross-aggregate validation** for financial events involving account movements, components, investments, liabilities, escrow, transfers, corrections and linked records. The purpose is to preserve financial meaning without implementing a full double-entry ledger. This is a **design specification**, not executable C# or permission to code.

**Precedence:** approved DESIGN-002 contracts and the conceptual/HLD requirements control. DESIGN-003 and DESIGN-004 are proposed storage and repository designs. Any mismatch is logged as an amendment rather than silently changing a domain contract. AMD-P1-BLOCKERS-001 (approved January 1, 2027) controls where it conflicts with earlier drafts of this document; the affected content cites its rule IDs. DESIGN-006 owns reconciliation matching/invalidation; DESIGN-007 owns import duplicate matching.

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
11. Liability and escrow associations identify related records only. They carry no independent monetary balance and do not add to the cash-side component sum (LIA-004, LIA-006).
12. Money and investment quantities/prices use exact decimal arithmetic under PREC-001–010, with no floating-point fallback.

## 3. Validation architecture and boundaries

**Local entity validation:** GUID identity, amount/currency/precision, lifecycle, component sum, revision, valid enum, category presence or explicit Uncategorized, and local kind consistency. Decimal precision, rounding and overflow checks follow PREC-004–010 (Section 9).

**Cross-aggregate domain validators:** receive an explicit immutable **EventValidationContext** containing the event, affected transactions and components, accounts, relevant investment activities/holdings, necessary relationship records, and historical state. Validators do not query SQLite or depend on WPF. They return a structured list of findings, not exceptions for expected business-rule failures.

**Application use case:** loads all required records through repositories, invokes local and cross-aggregate validators, evaluates reconciliation impact, obtains acknowledgment outside a write transaction if needed, reloads and revalidates, and commits all related writes plus audit atomically through one Unit of Work.

**Infrastructure:** enforces keys, checks, revision updates and transaction atomicity; it does not infer economic meaning from SQL joins. UI presents findings and decisions but cannot override invariants.

### 3.1 Proposed contracts (conceptual, not production code)

- `EventValidationContext`: event identity/kind/status, proposed active and voided transaction snapshots, account classification/currency, related investment activities and holding/security identities, relevant liability/escrow associations, current revisions, and operation intent.
- `EventValidationResult`: `IsValid`, ordered `ValidationFinding` values with stable rule ID, severity (`Error`, `ReviewRequired`, `Warning`), affected IDs, and user-safe explanation.
- `IFinancialEventValidator`: validate complete event context with no persistence calls.
- Focused validators: `TransactionComponentValidator`, `TransferEventValidator`, `LiabilityPaymentValidator`, `InvestmentEventValidator`, `EscrowAssociationValidator`, `EventLifecycleValidator`.
- Precision checks (PREC-004–010) are pure domain functions called by local entity and investment validators. They take explicit decimal operands, return findings, and never read or persist values.
- A coordinator invokes only validators applicable to the event. Avoid a giant validator with knowledge of every workflow.

**Failure policy:** Error prevents commit; ReviewRequired requires an explicit approved workflow (for example an unmatched imported transfer, the EVT-004 Pending exception) and must never be silently accepted as a completed event; Warning permits commit only where the approved domain rules allow it. Findings must be deterministic for identical input.

### 3.2 Event-wide rules and compatibility matrix (AMD-P1-BLOCKERS-001)

- **EVT-001:** A FinancialEvent coordinates related AccountTransactions and InvestmentActivities but is not itself a monetary posting. Each transaction has exactly one AccountId and EventId; each activity has one EventId. No full double-entry ledger is introduced.
- **EVT-002:** Each AccountTransaction is validated locally: nonnegative Money, explicit account movement direction, one or more components, exact component sum, compatible currency, valid lifecycle, and category/Uncategorized handling. ComponentDirection describes economic meaning and is independent of account movement direction.
- **EVT-003:** EventKind selects the allowed event context, not a blanket rule that every member transaction has the same TransactionKind. An event may contain several gross movements and distinct economic treatments.
- **EVT-004:** A completed event satisfies its subtype-specific required membership and amount/quantity relationships. A Pending event may contain active financially effective records only when the approved workflow explicitly allows an unresolved counterpart; no entries are fabricated. This is the Pending exception for imported unmatched sides.
- **EVT-005:** When a record moves between events, both old and new event contexts are validated. EventStatus `Voided` cannot silently hide still-active member movements; a coordinated void/reversal is required.
- **EVT-006:** Corrections, membership changes, audit revisions and related records commit atomically under the DESIGN-004 Unit of Work. Expected revisions are checked after user acknowledgment and immediately before writes.
- **EVT-007:** FinancialComponent has **no RelatedAccountId**. Cross-aggregate obligations and escrow use separate explicit associations (Section 8).
- **EVT-008:** If an event cannot be validated because a required relationship is absent, reject completed status or preserve an explicit Pending state. Principal, transfer and investment records are never silently reclassified as ordinary expense.

**Compatibility and required membership matrix (EVT-003, EVT-004):**

| EventKind | Valid initial event shape | Required validation | Pending exception |
|---|---|---|---|
| Ordinary | Ordinary Income/Expense/Adjustment AccountTransaction(s) | Each transaction's kind/components compatible; splits of one Expense remain Expense | No general pending exception |
| Transfer | Two linked internal account movements | Distinct existing accounts, equal magnitude, source Decrease/Transfer-Decrease, destination Increase/Transfer-Increase, no budget impact | Imported unmatched side may remain Pending |
| LiabilityPayment | Cash movement plus linked liability movement or documented nonduplicating principal/escrow association | Correct liability balance type, principal/interest/escrow treatment, no duplicate expense/principal | Unresolved imported counterpart requires review; not completed |
| Investment | Activity plus required cash/principal movement(s), or valid noncash activity | Purchase/sale quantity/cash consistency; reinvestment income and acquisition without duplicate cash; in-kind transfer conserves quantity | Unmatched imported investment/transfer side requires explicit review |
| Adjustment | Documented financial correction/adjustment | Purpose, direction, associated records and audit; no automatic plug to reconcile | No automatic balancing adjustment |

**Ordinary component compatibility:** Income uses Income; Expense uses Expense; Transfer uses Transfer; InvestmentPurchase/Sale uses InvestmentPrincipal with separately recorded fee Expense where appropriate; InvestmentIncome uses Income; Composite requires at least two distinct economic treatments; Adjustment requires explicit purpose. A mortgage cash transaction can be Composite with principal, interest and escrow components. Gross sale proceeds and fees remain separate AccountTransactions in the same event.

### 3.3 Subtype-specific checks (AMD-P1-BLOCKERS-001 §3.3)

- **Grocery purchase:** checking Decrease $125; Expense/Increase $125; budget expense $125.
- **Refund:** checking Increase $25; Expense/Decrease $25; budget expense reduced $25.
- **Card payment:** checking Decrease $750 with Transfer/Decrease; credit-card liability Decrease $750 with Transfer/Increase; zero new expense and zero consolidated net-worth change.
- **Investment sale:** cash Increase $1,000 gross; fee cash Decrease $5 as a separate transaction; activity Sale decreases quantity. The UI net of $995 is calculated, not authoritative.
- **Reinvestment:** income recognized once and quantity acquired without a second external cash effect.
- **Pending import:** an unmatched transfer movement affects its account balance but cannot be labeled completed or assumed to have zero household effect.

## 4. Core validation algorithm

For a proposed create, correction, void or restore, the validation sequence from AMD-P1-BLOCKERS-001 §3.3 applies in this order. Validators receive explicit data and never query SQLite.

1. **Load:** load the event and all affected roots (transactions, components, accounts, investment activities and holdings, associations, current revisions) through repositories into `EventValidationContext`. Confirm the event ID and all referenced aggregate IDs exist, are valid, and match the intended operation.
2. **Local invariants:** validate each transaction's account, currency, lifecycle, transaction date, amount, movement direction and exact component sum (EVT-001, EVT-002). Validate each component's kind, direction, category compatibility and nonnegative magnitude; preserve explicit Uncategorized handling. Confirm all active transactions reference the same event identity where required; unrelated event records are never silently linked. Apply PREC-004–010 to any quantity, price or derived decimal value.
3. **Classify subtype:** determine the EventKind context and each member's TransactionKind and economic treatment. Validate TransactionKind versus treatment. An ordinary split expense remains Expense; Composite requires at least two distinct economic treatments (EVT-003).
4. **Required associations:** apply the required membership matrix (Section 3.2) and dispatch transfer, liability/escrow, investment and adjustment validators based on actual treatments. A completed event lacking a required relationship is rejected; otherwise it remains explicitly Pending (EVT-004, EVT-008).
5. **Independent effects:** calculate the event's proposed **account-specific** movement effects and **economic** component effects separately. Never infer budget expense from account movement alone. Associations contribute no separate balance (LIA-004, LIA-006).
6. **Historical and reconciliation impact:** evaluate Pending/Voided status, restoration rules and old/new event contexts for moved records (EVT-005). Determine affected reconciliations without deciding DESIGN-006's downstream algorithm (REC-004).
7. **Revision revalidation:** check expected revisions for all mutated roots after any user acknowledgment and immediately before writes (EVT-006). If the impact set changed, acknowledgment is required again (REC-006).
8. **Atomic write:** persist all mutations and immutable audit records in one Unit of Work. Report success only after confirmed commit; uncertain commit outcome requires read-back verification, not blind retry.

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

**Important:** This table is a **default compatibility matrix**, not permission to reinterpret DESIGN-002's gross movement examples. Some investment and liability events contain multiple AccountTransactions of different kinds under one event. EVT-003: EventKind selects the allowed event context; cross-aggregate context, not EventKind alone, determines valid combinations. No hidden category conversion is permitted.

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

**Pending imported transfer (EVT-004 Pending exception):** one active unmatched imported movement, source or destination, may be stored under a `Pending` event. It changes its recorded account balance but is **not** a completed transfer; counterpart creation is prohibited until the matching or explicit review workflow authorizes it. The event must remain visible as unresolved. DESIGN-007 determines candidate matching and user decisions. Reporting must not assume a missing counterpart has zero consolidated impact.

**Example:** Checking −$500 and Savings +$500 share one Transfer event. Expense actual $0; consolidated asset change $0.

## 7. Credit-card and liability-payment validator

**Credit-card payment (DESIGN-002 CR-003):**

- Checking account movement: **Decrease** $750, Transfer component **Decrease** $750.
- Credit-card liability account movement: **Decrease** $750, Transfer component **Increase** $750.
- Same FinancialEventId; both AccountIds must exist; account balance types and currencies must be compatible; amounts equal.
- No payment component is an Expense. The original card purchase remains the source of spending actuals.
- Cash decreases and liability decreases by the same magnitude, leaving consolidated net worth unchanged by the payment itself.
- Any one-sided correction/void of a completed payment is invalid without coordinated linked correction.

**Other liability payments:** validate each economic component of the cash-side transaction independently. A checking payment may contain `LiabilityPrincipal`, interest `Expense` and `Escrow` components whose sum equals the cash withdrawal (LIA-006). The principal portion is not an expense. Linked mortgage/loan and escrow account movements are separate authoritative account effects (LIA-002, LIA-003). They do not add to the cash-side sum and must not duplicate the same economic effect. The mortgage example in Section 8 applies.

**Boundary:** a mortgage-servicer change must not create a new underlying obligation or erase history. A payment to an external party is classified by purpose; it is not automatically an Expense.

## 8. Escrow and liability association contract

The approved FinancialComponent does **not** contain `RelatedAccountId` (CR-002, EVT-007). For events involving principal/escrow, AMD-P1-BLOCKERS-001 (LIA-001–007) defines explicit event-level association records that identify the affected liability account, the cash-side component and the linked account transaction, and the escrow account when tracked. These are **association records**, not independent account movements, and they carry no monetary amount.

### Association shapes (LIA-004; AMD-P1-BLOCKERS-001 §4.3)

- `LiabilityEventAssociation`: `FinancialEventId`, `LiabilityAccountId` (a Liability-type Account), cash-side `FinancialComponentId`, linked liability `TransactionId`, role (`PrincipalIncrease`/`PrincipalReduction`). Unique per event and cash component, and unique per linked liability transaction within the event.
- `EscrowEventAssociation`: `FinancialEventId`, `EscrowAccountId` (an eligible Asset-type Account, used only when the escrow balance is tracked), cash-side `FinancialComponentId`, linked escrow `TransactionId`, role (`EscrowIncrease`/`EscrowDecrease`). Same uniqueness rules.

**Required rules:**

1. Referenced liability account has Liability balance type and referenced escrow account has Asset type (LIA-001, LIA-003). The linked transaction's AccountId matches the association's account, and the transaction and component belong to the same event (cross-row obligations in AMD §4.1).
2. Principal components and linked liability movements express **one** principal change, not two independent value changes (LIA-002). A cash-side `LiabilityPrincipal` component is an economic classification, not an additional liability posting.
3. Escrow is modeled as an eligible asset-type Account when its balance is tracked (LIA-003). An escrow contribution is an asset movement, not automatically an ordinary expense. The same funds cannot be counted both as a bank account and as a separate escrow-position value.
4. A completed liability payment with a principal component requires a liability-account decrease of the same principal magnitude. An escrow contribution with a tracked escrow account requires an escrow-account increase of the same magnitude. A separate interest Expense component contributes to spending exactly once (LIA-005).
5. Cash-side components sum exactly to the cash withdrawal. Linked liability and escrow movements are separate account effects and do **not** add to that sum (LIA-006).
6. Liability-side and escrow-side transactions each need valid components under DESIGN-002, validated as linked representations of the same principal/escrow event. They are not new budget activity, and no new ComponentKind is introduced (AMD §4.2).
7. If escrow is later disbursed for taxes or insurance, the ordinary expense is recognized according to its actual financial treatment, not again when money was initially set aside.
8. If the institution does not expose an escrow balance, escrow-account tracking may be deferred. The event cannot claim a verified tracked escrow asset without its account movement (LIA-007). A simplified external escrow treatment requires separate approval and is not modeled here.
9. Unmodeled escrow details must be shown as incomplete or review-needed, never silently invented.
10. All associations and affected records are written atomically.
11. Completion is rejected for an incorrect liability account type, a missing escrow movement, a duplicate association or mismatched event membership (AMD §9.2).

**Mortgage example (AMD §4.2):** a $1,600 checking Decrease has components LiabilityPrincipal/Decrease $800, Expense/Increase (interest) $600 and Escrow/Increase $200. The same event contains a mortgage liability transaction Decrease $800 and an escrow asset transaction Increase $200, each with valid components. Checking decreases $1,600, the liability decreases $800 and the escrow asset increases $200, so consolidated net worth decreases **$600**, matching the interest expense, assuming no other effects.

**Schema impact:** the shapes above follow AMD-P1-BLOCKERS-001 §4.3 (composite uniqueness on event and cash component, unique linked transaction per event, role CHECKs). DESIGN-003 must integrate them into the revised reference DDL with same-event and same-account validation, and verify them with migration tests (AMD §10). Until then, escrow implementation remains blocked. This document does not authorize creating speculative escrow balances.

## 9. Investment-event validator (DESIGN-002 CR-004)

**Common checks:** referenced holding exists and belongs to an eligible investment account; SecurityId is stable; quantity is nonnegative and precisely represented; activity date and event identity are valid; resulting derived holding quantity cannot be negative (shorts deferred). Quantity and price are canonical decimals with at most 8 fractional digits (PREC-001–003). Price convention and valuation rounding follow PREC-004–010. Zero is a valid holding value, but an individual activity that moves quantity requires positive quantity where its activity type requires it (PREC-001). Account cash, sweep holdings and reported account totals must not overlap.

| Activity | Required validation |
|---|---|
| OpeningPosition | Establish dated initial quantity without fabricating historical cash purchase; avoid double-counting subsequent activity |
| Purchase | Quantity increases; linked acquisition/principal cash movement and any separate fees are consistent and atomic |
| Sale | Quantity decreases, cannot oversell; gross proceeds and fees are distinct AccountTransactions; UI net is derived |
| Reinvestment | Income recognized once and acquisition recorded; no duplicated external cash inflow/outflow |
| TransferIn / TransferOut | Paired in-kind movements preserve consolidated security quantity; any pending unmatched side remains explicitly unresolved |
| QuantityAdjustment | Explicit documented reason, audited correction and no fabricated cash effect |

**Cash and price rules:** investment principal is not ordinary income/expense. A fee may be an Expense component where classified. Valuation uses latest eligible price effective on or before as-of date; missing/stale values are flagged. A money-market sweep position represented as a holding is **not** counted again as uninvested brokerage cash. Same Security in two accounts can have different bucket assignments.

**Precision validation (PREC-004–010):** validators reject quantities or prices with more than 8 fractional digits (PREC-001, PREC-002). They reject intermediate overflow, precision loss that could change cent rounding, and final signed-64-bit-cent Money overflow (PREC-006), with no silent truncation, clamping or floating-point fallback. Valuation uses `PerUnit` = `Q × P` and `PercentOfFaceValue` = `(Q × F × P) / 100` (PREC-007, PREC-008). `PercentOfFaceValue` requires a positive face denomination, and `PerUnit` has none (PREC-010). Each final holding value is rounded to cents with `MidpointRounding.AwayFromZero` (PREC-005). Totals sum the rounded holdings, then eligible nonoverlapping uninvested cash (PREC-009). Intermediate values keep full precision (PREC-004). The `securities.face_value_cents` CHECK is defined in AMD §2.2 and integrated by DESIGN-003. Valuation effective-date selection still follows FIN-002, and missing or stale values are not fabricated. Cost basis, tax lots and gains analytics remain deferred.

## 10. Event lifecycle and corrections

| Transition | Rule |
|---|---|
| New → Active | All required completed-event invariants satisfied; a completed event lacking a required relationship is rejected (EVT-004, EVT-008) |
| New → Pending | Explicit unresolved context; preserve actual active movements without fabricating counterpart |
| Pending → Active | Resolve counterpart/associations, validate complete event, commit atomically |
| Active → Voided | Coordinated void/reversal across related records; retain immutable history |
| Voided → Active | Authorized restoration, revalidate current state and dependent records |

**EventStatus is not a blanket inclusion switch.** An active transaction in a Pending event can affect balances; a Voided AccountTransaction does not. A Voided event cannot be used to silently hide still-active movements: such inconsistent states are validation errors requiring controlled resolution (EVT-005).

Corrections preserve stable IDs, sequential revisions, complete before/after snapshots, timestamp and reason where applicable. Reconciled changes require impact evaluation, acknowledgment, reload and revalidation; DESIGN-006 specifies the reopening/invalidation algorithm. If a transaction's event association changes, validate both old and new event contexts (EVT-005). Never delete an audit trail to make validation pass.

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

Findings include rule ID, affected event/transaction/component IDs and a concise user-safe message. Rule IDs include EVT, LIA and PREC identifiers. Precision, scale and overflow violations are ValidationError. A completed event lacking a required relationship is rejected under EVT-008 as ValidationError or BusinessConflict, according to its cause. Do not expose raw SQL or sensitive imported source data in routine logs.

## 12. Traceability and verification scenarios

| Scenario | Required assertions |
|---|---|
| Ordinary grocery expense | Checking −125; Expense/Increase 125; expense actual +125 |
| Grocery refund | Account +25; Expense/Decrease 25; expense actual −25 |
| Split expense | Components exactly sum to transaction; category split does not imply Composite |
| Internal transfer | Two linked movements, equal magnitude, no budget impact, zero consolidated effect |
| Pending imported transfer | One active movement allowed, Pending visible, no fabricated counterpart |
| Card purchase and payment | Purchase recognized once; linked payment changes cash and liability without additional expense |
| Mortgage payment | $1,600 checking Decrease with LiabilityPrincipal $800, interest Expense $600 and Escrow $200; liability Decrease $800 and escrow asset Increase $200; consolidated net worth −$600; $600 expense recognized once (AMD §9.2) |
| Incomplete liability/escrow association | Incorrect liability account type, missing escrow movement, duplicate association or mismatched event membership rejects completion |
| Pending imported transfer (AMD EVT-004) | Unmatched imported side remains Pending and financially effective; no fabricated counterpart |
| Investment purchase | Cash and activity quantity both commit; no ordinary principal expense |
| Investment sale with fee | Gross sale and fee separate; net display calculated; no oversell |
| Reinvestment | Income and acquisition recognized once, no duplicate cash |
| In-kind transfer | Quantity conserved across holdings; event linked atomically |
| Sweep holding | Cash-equivalent value counted once, not holding plus brokerage cash |
| Historical valuation | Never use a future-effective price; missing value marked incomplete |
| Correction/void/restore | Revision, audit, related event and reconciliation impact preserved |
| Failure on second write | Entire event rolls back, including audit and associations |
| Concurrent edit | Stale revision rejected; no partial write |
| Precision scale | 8 fractional digits accepted for quantity and price; 9 rejected; canonical TEXT round-trips (PREC-001–003) |
| PerUnit rounding | Q=3 × P=$10.005 gives $30.015, rounded to $30.02 with AwayFromZero (PREC-005, PREC-007) |
| Percent-of-face valuation | Q=10 units × F=$1,000 × P=98.50 gives $9,850.00 (PREC-008) |
| Precision overflow | Intermediate or final Money overflow fails; no floating point or silent rounding (PREC-006) |
| Rounded holding totals | Each holding is rounded before summation; sweep cash counted once (PREC-009) |

**Property-oriented cases:** every transaction's component sum equals its amount; completed internal transfer has equal paired magnitudes; all derived holdings remain nonnegative; active Expense/Income components alone drive ordinary budget actuals; a linked event cannot double-count its own cash or asset value; liability-side and escrow-side transactions carry valid components but contribute no ordinary budget actuals, and the cash-side component sum equals only the cash withdrawal (LIA-006).

**Integration tests:** execute against actual SQLite via DESIGN-004 Unit of Work; verify foreign keys, association persistence, rollback, immutable snapshots, revision conflicts, pending-to-completed transition and read-back after uncertain commit. Unit tests for validators must not require SQLite or WPF.

## 13. Dependencies, open design decisions and change control

| ID | Decision needed | Owner / consequence |
|---|---|---|
| EV-OPEN-03 | Formal compatibility matrix for mixed investment/liability event subtypes beyond the five EventKinds in Section 3.2 | Resolve with relevant use cases before those workflows |
| EV-OPEN-05 | Imported counterpart matching rules and pending reporting; duplicate candidate handling is decided by IMP-006–007 | DESIGN-007 integration; pending reporting rules still required |
| EV-OPEN-06 | Cross-event adjustment and reversal association semantics beyond EVT-005 and EVT-006 | Separate approved amendment before complex reversals |

**Resolved by AMD-P1-BLOCKERS-001** (integration into the affected documents remains gated in Section 14):

- **EV-OPEN-01** (escrow representation and association FKs): resolved by LIA-003, LIA-004 and AMD §4.3. DESIGN-003 DDL integration remains a gate.
- **EV-OPEN-02** (investment quantity/price scales and rounding): resolved by PREC-001–010.
- **EV-OPEN-04** (reconciliation downstream invalidation): resolved by REC-004–006 and AMD §5.2. DESIGN-006 integration remains a gate.

**No silent decisions:** if an implementation needs an association or treatment not specified here, stop and propose a focused amendment. Do not create a general ledger, new component kind, RelatedAccountId on components, independently authoritative derived totals or speculative domain service framework.

## 14. Acceptance and implementation gate

- [x] Event, transaction and component invariants documented.
- [x] Cross-aggregate validation pipeline and outcomes documented.
- [x] Completed and pending transfers distinguished.
- [x] Credit-card, liability, escrow and investment validation specified.
- [x] Lifecycle, correction, concurrency and atomicity rules specified.
- [x] Verification scenarios and traceability documented.
- [ ] Final integrated DESIGN-005 approval recorded by project owner.
- [ ] Remaining EV-OPEN items (EV-OPEN-03, EV-OPEN-05, EV-OPEN-06) resolved before affected implementation.
- [ ] DESIGN-003 integration of the association tables (AMD-P1-BLOCKERS-001 §4.3, §10) approved before escrow implementation.
- [ ] DESIGN-006/007 algorithms integrated before related workflows.
- [ ] AMD-P1-BLOCKERS-001 EVT, LIA and PREC content verified against integrated DESIGN-002 and DESIGN-003.

**Proposed approval statement:** I approve DESIGN-005 as the cross-aggregate financial-event validation baseline for Financial Tracker 1.0, subject to its explicitly listed downstream design dependencies. Approval does not authorize financial-domain coding.

**Revision history:** v1.0, January 1, 2027: consolidated financial-event validation design.

v1.1, January 1, 2027: incorporated AMD-P1-BLOCKERS-001 EVT-001–008 (event-wide rules, compatibility matrix, subtype checks, validation sequence), LIA-001–007 (liability/escrow associations and mortgage example) and PREC-004–010 validation, with the Pending exception preserved. Resolved EV-OPEN-01, -02 and -04; narrowed EV-OPEN-03, -05 and -06; added AMD §9.2 verification scenarios. Final integrated approval not recorded.
