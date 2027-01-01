# Financial Tracker 1.0
# DESIGN-006: Reconciliation Algorithms

| Field | Value |
|---|---|
| Document ID | DESIGN-006 |
| Version | 1.0 consolidated design draft |
| Status | Complete draft for integrated approval |
| Date | January 1, 2027 |
| Authority | Project Owner |
| Governing documents | Conceptual Design; HLD-001 v2.1; DESIGN-002; DESIGN-003; DESIGN-004; DESIGN-005; IMP-001; SES-001 |
| Implementation authorized | **No** |

## 1. Purpose and boundaries

Specify deterministic statement matching, reconciliation completion, controlled reopening and downstream invalidation for Financial Tracker 1.0. The initial focus is checking, savings and credit-card accounts. Reconciliation verifies **account-specific recorded movements** against institution statements, not economic expense classification. A completed reconciliation is historical evidence, not a replacement for the transaction-derived balance.

This is a design deliverable only. SQL implementation, WPF dialogs, CSV parsing and financial-domain code are excluded. Approved DESIGN-002/HLD contracts control if any proposed detail conflicts.

## 2. Binding rules and terminology

- A `ReconciliationSession` belongs to exactly one Account and has statement start/end dates, signed statement ending balance, revision and status: `InProgress`, `Completed`, `Reopened`, `Abandoned`.
- `AccountTransaction` clearance is independently `Uncleared`, `Cleared`, or `Reconciled`. Clearance is not the same as session membership or immutable completed verification evidence (DESIGN-002 CR-007).
- A completed session requires **zero difference**, valid transaction membership and atomic persistence of session status, transaction clearance and an immutable completed snapshot.
- A transaction cannot belong to multiple **currently completed** reconciliations for the same account. Earlier completed snapshots are never erased by reopening.
- Statement entry matching may be one-to-many, because gross AccountTransactions belonging to one event can net to one statement entry. `FinancialEventId` is **not** a statement-entry ID.
- Outstanding transactions from an earlier period may clear in a later statement period. TransactionDate controls budgets, not statement membership. PostingDate may help matching without replacing TransactionDate.
- Reconciled changes require explicit impact evaluation and user acknowledgment, then reload and revalidation before mutation. Abandoned sessions do not establish verified balances.

**Definitions:** `CurrentMembership` means mutable session-to-transaction association; `VerificationSnapshot` means immutable evidence captured on completion; `Reopened` means a previously completed session is under correction; `Invalidated` is a **derived verification condition**, not a fifth session lifecycle status.

## 3. Reconciliation amount and balance conventions

For a transaction-based account, the authoritative balance at date D is its opening signed balance plus active account movements from the opening date through D. AccountMovementDirection `Increase` adds cents and `Decrease` subtracts cents for both asset and liability balance types; net worth applies account balance type separately.

**Account-specific signed movement** `effect(t) = +amount_cents` for Increase, `-amount_cents` for Decrease. The signed sum for a matched group is `Σ effect(t)`, never the sum of absolute component amounts.

**Statement opening reference:** for the first reconciliation, use the account's opening balance plus already recorded movements before the statement's coverage boundary, subject to opening-date rules. For later statements, use the **latest applicable verified closing position** and its covered transaction set as a baseline, not simply every transaction with TransactionDate in the new statement month. The baseline must be revalidated when historical records change.

**Difference:** `statementEndingBalance - (verifiedOpeningBalance + sum(effect of newly cleared matched transactions))`. Completion requires difference exactly zero cents. The displayed difference is signed and should explain which side is higher. Never create a balancing adjustment automatically.

**Critical distinction:** the complete ledger balance at statement end may differ from the statement balance because of uncleared/outstanding activity. A reconciliation's cleared-balance calculation includes its verified baseline plus the transactions assigned to that statement, not all active transactions dated through statement end.

**No silent cutoff assumptions:** statement start/end dates describe the institution statement, while membership determines which recorded transactions cleared. Transactions dated before statement start can legitimately belong to this statement. Future-dated transactions ordinarily require review rather than automatic acceptance.

## 4. Proposed session data and invariants

### 4.1 Session data

- `ReconciliationSessionId`, `AccountId`, statement start/end dates, signed statement ending balance, lifecycle status and optimistic revision.
- `ReconciliationEntry`: optional captured statement row identity, statement date, reference, signed amount, description and stable ID. Manually reconciled statements may have no individually entered statement rows.
- `ReconciliationMember`: session, transaction, optional matched statement entry, account-specific signed contribution and current matching state **derived from referenced transaction** rather than an independent authoritative amount.
- `ReconciliationRevision`: immutable completed snapshot of statement context, opening baseline, matched transaction IDs/revisions and effects, statement-entry associations, calculated difference, completion time, and predecessor verification dependency.

### 4.2 Required checks

1. All current member transactions belong to the session's AccountId and are active at completion.
2. Each statement entry belongs to the same session as its matching member records.
3. No transaction belongs to two currently Completed sessions for that account.
4. A statement entry's matched transaction effects sum exactly to the statement entry's signed amount (when statement rows are explicitly recorded).
5. Session statement dates are ordered, but member transaction dates are not required to fall inside that range.
6. Completion difference is zero cents, without floating point, implicit rounding or invented adjustment.
7. A completed verification snapshot is immutable, even after reopening, correction or later invalidation.
8. All relevant revisions and verified baseline dependencies are current when completion commits.
9. Session state, member associations, transaction clearance and snapshot append commit in one Unit of Work.

**Schema dependency:** DESIGN-003's `reconciliation_members` currently permits an `entry_id` from a different session and cannot alone enforce same-account membership. DESIGN-006 requires composite foreign-key enforcement where practical plus application validation. The snapshot must persist sufficient baseline/dependency details; the current JSON snapshot column can hold them, but its versioned contract must be specified before implementation.

## 5. Matching algorithm

### 5.1 Candidate discovery

For each unmatched statement entry, retrieve active transactions **in the selected account** that are not already assigned to another currently Completed session. Search a configurable review window around statement/posting dates, but never make date proximity a hard correctness rule. Include older outstanding checks and deposits. Candidate ordering should be deterministic and stable.

Candidate evidence, in suggested order:

1. Exact signed account effect and currency.
2. Exact reference/check number when present, preserving leading zeros; absence does not prove duplication.
3. Posting date, if recorded, then transaction date.
4. Description/payee/source provenance as supporting evidence.
5. Shared FinancialEventId for possible gross-to-net grouping, **restricted to this account**.

Candidate matching is a suggestion, not an automatic assertion of statement truth. Equal amount/date alone is insufficient for irreversible acceptance; multiple plausible candidates are shown for review.

### 5.2 One-to-one match

- Confirm statement entry and candidate transaction belong to same account and have equal signed effect.
- Record explicit membership and statement-entry association.
- Mark transaction Cleared in the in-progress workflow; `Reconciled` is assigned only on successful completion.

### 5.3 One-to-many gross match

- Select multiple active transactions for the **same account** whose signed effects sum to the statement entry amount.
- Related event membership is useful evidence but is not sufficient on its own; verify the selected records represent the statement row.
- Do not include transactions from the other account of a transfer or card payment.
- Do not net separate financial components inside a single transaction to bypass the approved component-sum invariant.

**Example:** brokerage cash sale proceeds `+1000.00` and fee `-5.00`, recorded as two gross AccountTransactions in the same account and event, match one statement entry of `+995.00`. Both remain separate ledger records.

### 5.4 Manual statement without individual entry rows

Users may mark eligible account transactions cleared and reconcile against the statement ending balance without entering every statement line. Membership is still explicit; the final zero-difference check and immutable snapshot are mandatory. A zero difference does not independently prove every statement line was correctly identified, so the UI must not claim transaction-level matching evidence that was never recorded.

### 5.5 Duplicate and ambiguity safeguards

Never silently discard a second check with the same date and amount. Distinct reference numbers are strong disambiguating evidence but are not globally unique. No-reference transactions remain valid. A transaction already reconciled to a different currently completed session is ineligible unless that prior session is explicitly reopened and its dependency impact addressed.

## 6. Reconciliation completion algorithm

1. Load session and account with expected revisions; require `InProgress` or authorized `Reopened` state.
2. Load current membership, active transactions, statement entries if any, and the applicable verified baseline/dependency chain.
3. Validate account identity, membership uniqueness, row-to-entry associations, transaction lifecycle, currency and signed effects.
4. Recompute baseline and cleared ending balance using **current** transaction revisions; calculate exact cent difference.
5. If nonzero, return discrepancy and do not complete; do not fabricate an adjustment.
6. If zero, construct a versioned immutable verification snapshot containing the inputs, transaction revisions, dependency IDs, calculated closing value and completion timestamp.
7. In one Unit of Work, check revisions again; set eligible member clearance to Reconciled; update session to Completed; append snapshot; commit.
8. Return success only after confirmed commit. If commit outcome is unknown, read back by stable session/snapshot identity before retry.

**Snapshot completeness:** include account ID, statement period and balance, verified opening baseline, matched member IDs/revisions/effects, statement-row matches (when captured), calculated difference, completion time, snapshot schema version, and upstream snapshot identity. A checksum may help detect corruption but does not replace immutable storage and backup.

## 7. Reopening and downstream invalidation

### 7.1 Impact evaluation

A proposed correction, void, restore, date/account/direction/amount change, event relink or component correction is evaluated against:

- Direct membership in a currently Completed reconciliation.
- Historical opening-balance or transaction changes affecting the verified opening baseline of later statements.
- Changes to transaction account assignment or clearance membership.
- Earlier completed snapshot dependencies whose closing verification feeds later sessions.

A change to category alone does not necessarily alter statement balance, but because reconciled transaction changes are audited and protected, it still requires the approved acknowledgment workflow and explicit assessment of whether verification is affected.

### 7.2 Dependency graph

Treat completed verification snapshots as nodes in an **account-specific chronological dependency graph**. An edge `A → B` means B used A's verified closing position and covered set as its baseline. Store predecessor snapshot ID explicitly in the versioned snapshot, not only an inferred date ordering. Do not create cross-account dependency edges merely because two transactions share a FinancialEventId.

### 7.3 Proposed invalidation algorithm

1. Identify all directly affected completed snapshots from transaction membership, opening position, or altered historical balance effect.
2. Traverse the transitive closure of their downstream dependency edges **for the affected account**.
3. Mark each reached snapshot's **current verification condition** as `NeedsReverification`, while preserving immutable original evidence. This is a derived status or separate mutable verification-state record, not an edit to the snapshot or a new ReconciliationSession lifecycle enum.
4. Show the affected session list and consequences to the user **before** correction. Require explicit acknowledgment.
5. On execution, reload and revalidate revisions and impact graph, then atomically persist the financial correction, audit, reopening/current verification state and affected clearance changes. If the graph changed after acknowledgment, request renewed acknowledgment.
6. Reconcile affected sessions in dependency order. New completion appends a new immutable snapshot referencing the currently valid predecessor; original snapshots remain accessible as historical evidence.

**Conservative rule:** if the system cannot prove an earlier change leaves a downstream verified baseline and membership unchanged, flag the downstream session for reverification rather than silently treating it as valid. Do not mark unrelated accounts invalid.

### 7.4 Reopening versus invalidation

- `Reopened` is a deliberate session lifecycle transition enabling correction of that session.
- `NeedsReverification` means previously completed evidence is no longer authoritative for current verification. The historical session can still have a completed snapshot; it is not erased or retroactively rewritten.
- `Abandoned` is permitted for an unfinished/reopened working session as defined by the domain workflow, but it never creates new verified evidence or erases old snapshots.
- A downstream session may remain historically `Completed` while its current verification condition is `NeedsReverification`; it must not be presented as currently verified.

**Schema amendment required:** DESIGN-003 does not yet have a mutable verification-state/dependency table. Preferred minimal addition: `reconciliation_verification_state(session_id, current_snapshot_id, verification_state, revision)` plus predecessor snapshot ID in each immutable revision's structured payload or an explicit FK. Final persistence design must prevent stale derived status and support atomic propagation.

## 8. Clearance state and history

- `Uncleared`: not confirmed against statement evidence.
- `Cleared`: selected as cleared or matched in an in-progress session, but not yet completed verification.
- `Reconciled`: currently associated with a valid completed verification, subject to current verification condition.

On reopening/invalidation, do not simply delete membership or reset all transactions. Recompute current clearance from active session membership and valid completed verification, preserving earlier immutable snapshots. A transaction formerly reconciled in an invalidated snapshot may display a distinct **verification warning** even if its stored clearance remains Reconciled pending controlled state transition. Avoid contradictory UI labels by deriving effective clearance/verification display from both status and current verification condition.

## 9. Special cases and edge conditions

| Case | Required handling |
|---|---|
| Outstanding check | Can clear in later statement regardless of TransactionDate |
| Same-day same-amount checks | Both preserved; reference numbers and user review disambiguate |
| Credit-card payment | Reconcile each account side against its own statement; one event does not imply same statement membership |
| Internal transfer | Each account side reconciles independently; pending imported side remains unresolved |
| Investment sale and fee | One statement entry may match two gross transactions in same account |
| Refund/reversal | Use signed account movement; economic category direction is not statement effect |
| Voided transaction | Cannot be a valid current completed member without reopening/invalidation |
| Opening-balance correction | Re-evaluate all dependent completed sessions for that account |
| Date-only correction | Budget period may change; statement membership remains explicit; reconciliation impact still assessed |
| Account reassignment | Both old and new account histories and verification dependencies assessed |
| Repeated completion | No duplicate snapshot for same committed operation; revision and stable operation IDs prevent blind retry |
| Zero-activity statement | Can complete when verified opening balance equals statement ending balance, with explicit empty membership evidence |
| Nonzero discrepancy | Cannot complete; user must resolve, not auto-adjust |
| Concurrent edit | Stale revisions abort completion/reopening without partial writes |

## 10. Application and persistence contracts

**Application use cases:** `StartReconciliation`, `FindStatementCandidates`, `MatchStatementEntry`, `SetClearedMembership`, `PreviewCompletion`, `CompleteReconciliation`, `EvaluateReconciledCorrectionImpact`, `ReopenReconciliation`, `ReverifyReconciliation`.

**Suggested cohesive inputs:** account/session ID, expected revisions, statement context, selected transaction IDs and optional entry ID; request objects group related inputs under SES-001 parameter limits. Read models carry exact signed amounts, statement dates, matching evidence and current verification condition.

**Transaction boundary:** all completion, reopening and correction writes use DESIGN-004's shared Unit of Work. Impact preview and user acknowledgment occur **outside** a long-running write transaction; execution reloads and revalidates. SQL remains parameterized; no database access from Domain validators or WPF ViewModels.

**Failure outcomes:** validation error, nonzero difference, ambiguous match, missing record, business conflict, acknowledgment required, concurrency conflict, cancellation, infrastructure failure and uncertain commit outcome. None may be reported as successful completion.

## 11. Verification scenarios and tests

### Core arithmetic

1. Opening +10,000, cleared +5,000 and -3,000, statement 12,000: difference zero; completion succeeds.
2. Same records, statement 11,800: difference -200; completion rejected without adjustment.
3. Ledger includes an additional uncleared -400: current ledger 11,600, but cleared statement 12,000 still reconciles.
4. Credit-card liability opening 1,000 and payment movement -750: statement liability 250; payment not an expense.
5. Sale +1,000 and fee -5 match one +995 statement row, preserving two gross transactions.

### Matching

6. Earlier outstanding check appears in later statement and can be matched.
7. Two checks on same date for same amount with references 1025 and 1026 remain separate candidates.
8. A statement row cannot be matched to a transaction from another account.
9. A member cannot reference a statement entry from a different session.
10. One transaction cannot belong to two currently completed sessions for the same account.
11. Manual statement completion without imported statement rows preserves explicit membership and does not invent row-level matches.

### Historical integrity and concurrency

12. Correction to a completed member requires impact acknowledgment; original snapshot remains immutable.
13. Earlier balance-affecting correction marks all downstream dependent snapshots for reverification.
14. Unrelated account reconciliation remains valid.
15. Category-only edit is audited and assessed; it does not automatically imply a changed statement balance.
16. Concurrent transaction/session edit after acknowledgment causes revalidation failure and no partial commit.
17. Failure while appending snapshot rolls back status and clearance changes.
18. Reopening then recompleting creates a new snapshot; previous completed evidence remains queryable.
19. Abandoned in-progress session does not create verified balance.
20. Uncertain commit result is verified by stable snapshot/session identity before retry.

**Integration tests** run against real SQLite and verify foreign keys, membership uniqueness, transaction rollback, immutable snapshots, revision checks, graph propagation and migration compatibility. **Domain tests** exercise signed arithmetic, matching eligibility and dependency traversal without SQLite or WPF.

## 12. Design dependencies and amendments

| ID | Required resolution | Owner |
|---|---|---|
| REC-DEP-01 | Add current verification state and explicit snapshot predecessor dependency to schema | DESIGN-003 amendment |
| REC-DEP-02 | Enforce same-session statement entry membership and same-account transaction membership | DESIGN-003 + DESIGN-004 |
| REC-DEP-03 | Define stable snapshot JSON structure and schema version | DESIGN-003 + DESIGN-006 |
| REC-DEP-04 | Decide whether statement-entry amounts are optional in manual reconciliation and how entered rows are validated | Reconciliation use-case design |
| REC-DEP-05 | Formalize baseline coverage when the first tracked statement begins after opening date and historical data is partial | Reconciliation use-case design |
| REC-DEP-06 | Integrate pending transfer and import duplicate review without conflating statement matching | DESIGN-007 |

**Recommended resolution:** adopt the explicit snapshot dependency graph and mutable verification-state record. This is more reliable than attempting to infer all downstream dependencies solely from statement dates.

## 13. Acceptance gate and change control

- [x] Statement matching algorithm, including one-to-many gross movements, specified.
- [x] Exact signed reconciliation arithmetic and outstanding-transaction behavior specified.
- [x] Completion, membership, clearance and immutable snapshot rules specified.
- [x] Reopening and downstream invalidation algorithm specified.
- [x] Edge cases, failure outcomes and verification tests specified.
- [ ] Project owner records final integrated DESIGN-006 approval.
- [ ] REC-DEP-01 through REC-DEP-05 resolved before reconciliation implementation.
- [ ] DESIGN-003/004 amendments incorporated where required.

**Proposed approval statement:** I approve DESIGN-006 as the authoritative reconciliation matching and downstream invalidation design baseline, subject to the listed schema and use-case dependencies. This approval does not authorize implementation.

**Revision history:** v1.0, January 1, 2027: consolidated reconciliation algorithm specification.
