# Financial Tracker 1.0
# DESIGN-006: Reconciliation Algorithms

| Field | Value |
|---|---|
| Document ID | DESIGN-006 |
| Version | 1.1 consolidated design draft (amended by AMD-P1-BLOCKERS-001) |
| Status | Complete draft for integrated approval; REC/RIF amendment incorporated, final approval not recorded |
| Date | January 1, 2027 |
| Authority | Project Owner |
| Governing documents | Conceptual Design; HLD-001 v2.1; DESIGN-002; DESIGN-003; DESIGN-004; DESIGN-005; IMP-001; SES-001; AMD-P1-BLOCKERS-001 |
| Amendment | AMD-P1-BLOCKERS-001 v1.0, approved as written January 1, 2027: REC-001–008 and RIF-001–006 |
| Implementation authorized | **No** |

## 1. Purpose and boundaries

Specify deterministic statement matching, reconciliation completion, controlled reopening and downstream invalidation for Financial Tracker 1.0. The initial focus is checking, savings and credit-card accounts. Reconciliation verifies **account-specific recorded movements** against institution statements, not economic expense classification. A completed reconciliation is historical evidence, not a replacement for the transaction-derived balance.

This is a design deliverable only. SQL implementation, WPF dialogs, CSV parsing and financial-domain code are excluded. Approved DESIGN-002/HLD contracts control if any proposed detail conflicts.

**Amendment reference:** AMD-P1-BLOCKERS-001 (approved January 1, 2027) supplies the binding reconciliation dependency decisions REC-001–008 and membership decisions RIF-001–006 incorporated in Sections 2, 4, 6, 7, 8, 11 and 12. Its schema fragments are design content; DESIGN-003 DDL integration and SQLite migration verification remain pending.

## 2. Binding rules and terminology

- A `ReconciliationSession` belongs to exactly one Account and has statement start/end dates, signed statement ending balance, revision and status: `InProgress`, `Completed`, `Reopened`, `Abandoned`.
- `AccountTransaction` clearance is independently `Uncleared`, `Cleared`, or `Reconciled`. Clearance is not the same as session membership or immutable completed verification evidence (DESIGN-002 CR-007).
- A completed session requires **zero difference**, valid transaction membership and atomic persistence of session status, transaction clearance, an immutable completed snapshot and verification state `Valid` (REC-003).
- A transaction cannot belong to multiple **currently valid Completed** reconciliations for the same account (RIF-003). Earlier completed snapshots are never erased by reopening.
- Statement entry matching may be one-to-many, because gross AccountTransactions belonging to one event can net to one statement entry. `FinancialEventId` is **not** a statement-entry ID.
- Outstanding transactions from an earlier period may clear in a later statement period. TransactionDate controls budgets, not statement membership. PostingDate may help matching without replacing TransactionDate.
- Reconciled changes require explicit impact evaluation and user acknowledgment, then reload and revalidation before mutation. Abandoned sessions do not establish verified balances.

**Definitions:** `CurrentMembership` means mutable session-to-transaction association; `VerificationSnapshot` means immutable evidence captured on completion; `Reopened` means a previously completed session is under correction; `NeedsReverification` is the **mutable verification-state value** (REC-003), paired with `Valid`; neither is a fifth session lifecycle status.

## 3. Reconciliation amount and balance conventions

For a transaction-based account, the authoritative balance at date D is its opening signed balance plus active account movements from the opening date through D. AccountMovementDirection `Increase` adds cents and `Decrease` subtracts cents for both asset and liability balance types; net worth applies account balance type separately.

**Account-specific signed movement** `effect(t) = +amount_cents` for Increase, `-amount_cents` for Decrease. The signed sum for a matched group is `Σ effect(t)`, never the sum of absolute component amounts.

**Statement opening reference:** for the first reconciliation, use the account's opening balance plus explicitly covered earlier movements up to a recorded coverage boundary with a completeness status. If historical coverage is partial, a documented opening verification baseline is required rather than an assumed complete ledger (REC-008; Section 4.4). For later statements, use the **latest applicable verified closing position** and its covered transaction set as a baseline, not simply every transaction with TransactionDate in the new statement month. The baseline must be revalidated when historical records change.

**Difference:** `statementEndingBalance - (verifiedOpeningBalance + sum(effect of newly cleared matched transactions))`. Completion requires difference exactly zero cents. The displayed difference is signed and should explain which side is higher. Never create a balancing adjustment automatically.

**Critical distinction:** the complete ledger balance at statement end may differ from the statement balance because of uncleared/outstanding activity. A reconciliation's cleared-balance calculation includes its verified baseline plus the transactions explicitly assigned to that statement, not all active transactions dated through statement end (REC-007).

**No silent cutoff assumptions:** statement start/end dates describe the institution statement, while membership determines which recorded transactions cleared. Transactions dated before statement start can legitimately belong to this statement. Future-dated transactions ordinarily require review rather than automatic acceptance.

## 4. Proposed session data and invariants

### 4.1 Session data

- `ReconciliationSessionId`, `AccountId`, statement start/end dates, signed statement ending balance, lifecycle status and optimistic revision.
- `ReconciliationEntry`: optional captured statement row identity, statement date, reference, signed amount, description and stable ID. Manually reconciled statements may have no individually entered statement rows.
- `ReconciliationMember`: session, AccountId (RIF-001), transaction, optional matched statement entry, account-specific signed contribution and current matching state **derived from referenced transaction** rather than an independent authoritative amount.
- `ReconciliationRevision`: immutable completed snapshot (`reconciliation_revisions`) defined in Section 4.4 (REC-001), with its predecessor dependency stored in `reconciliation_snapshot_dependencies` (REC-002).
- `ReconciliationVerificationState`: mutable per-session `Valid` or `NeedsReverification` value, current snapshot pointer and revision (REC-003; Section 4.3).

### 4.2 Required checks

1. All current member transactions belong to the session's AccountId (RIF-001) and are active at completion (RIF-004).
2. Each statement entry belongs to the same session as its matching member records.
3. No transaction belongs to two currently valid Completed reconciliations for that account; a session whose verification state is `NeedsReverification` is not currently valid (RIF-003).
4. A statement entry's matched transaction effects sum exactly to the statement entry's signed amount (when statement rows are explicitly recorded).
5. Session statement dates are ordered, but member transaction dates are not required to fall inside that range.
6. Completion difference is zero cents, without floating point, implicit rounding or invented adjustment.
7. A completed verification snapshot and its dependency row are immutable (Section 4.5), even after reopening, correction or later invalidation.
8. All relevant revisions and verified baseline dependencies are current when completion commits.
9. Session state, member associations, transaction clearance, snapshot append and verification state commit in one Unit of Work.
10. A verification state's current snapshot, when set, belongs to the same session (Section 4.3).

**Schema dependency (resolved by RIF-001–005 and REC-001–003):** DESIGN-003's `reconciliation_members` cannot alone enforce same-account and same-session membership. Composite foreign keys (Section 4.3) enforce what SQLite can express, application validation enforces the remainder, and the versioned JSON snapshot contract is specified in Section 4.4. DESIGN-003 must incorporate these before implementation.

### 4.3 Membership and verification-state constraints (RIF-001–005, REC-003)

Composite keys are the DESIGN-006 membership contract. Parent keys must exist before the composite references, and table rebuilds may be required (Section 6.1 migration note).

```sql
-- Parent keys required by composite references:
-- reconciliation_sessions: UNIQUE(id, account_id)
-- reconciliation_entries:  UNIQUE(session_id, id)
-- account_transactions:    UNIQUE(id, account_id)

CREATE TABLE reconciliation_members (
  session_id TEXT NOT NULL,
  account_id TEXT NOT NULL,
  transaction_id TEXT NOT NULL,
  entry_id TEXT,
  -- other columns per DESIGN-003
  PRIMARY KEY (session_id, transaction_id),
  FOREIGN KEY (session_id, account_id) REFERENCES reconciliation_sessions(id, account_id),
  FOREIGN KEY (transaction_id, account_id) REFERENCES account_transactions(id, account_id),
  FOREIGN KEY (session_id, entry_id) REFERENCES reconciliation_entries(session_id, id)
) STRICT;

CREATE TABLE reconciliation_verification_state (
  session_id TEXT PRIMARY KEY REFERENCES reconciliation_sessions(id),
  current_snapshot_id TEXT,
  verification_state TEXT NOT NULL CHECK(verification_state IN ('Valid','NeedsReverification')),
  revision INTEGER NOT NULL CHECK(revision > 0),
  FOREIGN KEY (session_id, current_snapshot_id) REFERENCES reconciliation_revisions(session_id, id)
) STRICT;
```

The Section 5.1 state fragment is adopted with one strengthening: the composite foreign key on `(session_id, current_snapshot_id)` enforces that the current snapshot belongs to its session. A NULL `entry_id` or `current_snapshot_id` creates no association and is not a foreign-key failure; this is intentional for manual reconciliation (Section 5.4).

Application validation remains responsible for session status, current verification condition, active transaction lifecycle, and cross-session RIF-003 uniqueness. Membership writes that change completed members follow Section 7.

### 4.4 Immutable verification snapshot (REC-001, REC-002, REC-008)

```sql
CREATE TABLE reconciliation_revisions (
  id TEXT PRIMARY KEY,
  session_id TEXT NOT NULL,
  account_id TEXT NOT NULL,
  account_sequence INTEGER NOT NULL CHECK(account_sequence > 0),
  schema_version INTEGER NOT NULL CHECK(schema_version > 0),
  completed_at TEXT NOT NULL,
  payload_json TEXT NOT NULL CHECK(json_valid(payload_json)),
  UNIQUE(session_id, id),
  UNIQUE(account_id, account_sequence),
  FOREIGN KEY (session_id, account_id) REFERENCES reconciliation_sessions(id, account_id)
) STRICT;
```

`account_sequence` is the per-account, monotonically increasing position assigned when a snapshot is appended. `payload_json` is schema version 1 and contains:

- `statement`: `startDate`, `endDate` (ISO dates) and `endingBalanceCents` (signed exact cents).
- `baseline`: `predecessorSnapshotId`, null only for the account's first verified session; `openingBalanceCents`; and `coverage` with `boundaryDate` and `completeness` (`FullAccountHistory` or `DocumentedOpeningBaseline`). Coverage is recorded for the first session; later sessions inherit the predecessor's closing position (REC-008).
- `members`: array of `transactionId`, `transactionRevision`, `signedEffectCents` and `statementEntryId` (null when none), sorted by `transactionId`.
- `statementEntries`: array of `entryId`, `signedAmountCents` and `matchedEffectCents`; empty when no statement rows were captured.
- `matchingEvidence`: `RowLevel` or `ManualBalanceOnly`. The UI must not claim row-level matching evidence for `ManualBalanceOnly` (Section 5.4).
- `clearedEffectCents`, `closingClearedBalanceCents` (opening plus cleared effects) and `differenceCents`, which must be `0`.
- `sessionId`, `accountId`, `snapshotId`, `schemaVersion` and `completedAt` (UTC ISO 8601).

Money values are integer cents only; floating-point values are prohibited. The predecessor recorded here must equal the dependency row in Section 4.5. It is the snapshot whose closing position and covered set were actually used, never one inferred from statement dates or a shared FinancialEventId (REC-002).

### 4.5 Immutability and dependency-graph triggers (REC-002, REC-005)

The `reconciliation_snapshot_dependencies` table is as in Section 5.1. Snapshot and dependency rows are append-only:

```sql
CREATE TRIGGER trg_reconciliation_revisions_no_update
BEFORE UPDATE ON reconciliation_revisions
BEGIN SELECT RAISE(ABORT, 'reconciliation revisions are immutable'); END;

CREATE TRIGGER trg_reconciliation_revisions_no_delete
BEFORE DELETE ON reconciliation_revisions
BEGIN SELECT RAISE(ABORT, 'reconciliation revisions are immutable'); END;

CREATE TRIGGER trg_reconciliation_snapshot_dependencies_no_update
BEFORE UPDATE ON reconciliation_snapshot_dependencies
BEGIN SELECT RAISE(ABORT, 'snapshot dependencies are immutable'); END;

CREATE TRIGGER trg_reconciliation_snapshot_dependencies_no_delete
BEFORE DELETE ON reconciliation_snapshot_dependencies
BEGIN SELECT RAISE(ABORT, 'snapshot dependencies are immutable'); END;

CREATE TRIGGER trg_reconciliation_snapshot_dependencies_valid_predecessor
BEFORE INSERT ON reconciliation_snapshot_dependencies
WHEN NEW.predecessor_snapshot_id IS NOT NULL AND EXISTS (
  SELECT 1
  FROM reconciliation_revisions AS p
  JOIN reconciliation_revisions AS s ON s.id = NEW.snapshot_id
  WHERE p.id = NEW.predecessor_snapshot_id
    AND (p.account_id <> s.account_id OR p.account_sequence >= s.account_sequence)
)
BEGIN SELECT RAISE(ABORT, 'predecessor must belong to the same account and precede the snapshot'); END;
```

Each dependency row is inserted in the same Unit of Work as its new snapshot and may reference only an earlier snapshot of the same account. Therefore the graph is acyclic by construction; domain validation performs the same checks before insert, and the trigger is the database backstop. `reconciliation_verification_state` is mutable and is not covered by these triggers; its `revision` column provides optimistic concurrency.

## 5. Matching algorithm

### 5.1 Candidate discovery

For each unmatched statement entry, retrieve active transactions **in the selected account** that are not already assigned to another currently valid Completed session (RIF-003). Search a configurable review window around statement/posting dates, but never make date proximity a hard correctness rule. Include older outstanding checks and deposits. Candidate ordering should be deterministic and stable.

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

Never silently discard a second check with the same date and amount. Distinct reference numbers are strong disambiguating evidence but are not globally unique. No-reference transactions remain valid. A transaction already reconciled to a different currently valid Completed session (RIF-003) is ineligible unless that prior session is explicitly reopened and its dependency impact addressed.

## 6. Reconciliation completion algorithm

1. Load session and account with expected revisions; require `InProgress` or authorized `Reopened` state.
2. Load current membership, active transactions, statement entries if any, and the applicable verified baseline/dependency chain.
3. Validate account identity, membership uniqueness, row-to-entry associations, transaction lifecycle, currency and signed effects.
4. Recompute baseline and cleared ending balance using **current** transaction revisions; calculate exact cent difference.
5. If nonzero, return discrepancy and do not complete; do not fabricate an adjustment.
6. If zero, construct the immutable schema version 1 snapshot defined in Section 4.4 (REC-001), including the predecessor dependency (REC-002) and completion timestamp.
7. In one Unit of Work, check revisions again; set eligible member clearance to Reconciled; update session to Completed; append the snapshot and its dependency row; upsert `reconciliation_verification_state` to `Valid` with `current_snapshot_id` set to the new snapshot; commit.
8. Return success only after confirmed commit. If commit outcome is unknown, read back by stable session/snapshot identity before retry.

**Snapshot completeness:** the required contents are the schema version 1 payload in Section 4.4 (REC-001, REC-008). A checksum may help detect corruption but does not replace immutable storage and backup.

## 7. Reopening and downstream invalidation

### 7.1 Impact evaluation

A proposed correction, void, restore, date/account/direction/amount change, event relink or component correction is evaluated against:

- Direct membership in a currently valid Completed reconciliation (`Valid` verification state).
- Historical opening-balance or transaction changes affecting the verified opening baseline of later statements.
- Changes to transaction account assignment or clearance membership.
- Earlier completed snapshot dependencies whose closing verification feeds later sessions.

A change to category alone does not necessarily alter statement balance, but because reconciled transaction changes are audited and protected, it still requires the approved acknowledgment workflow and explicit assessment of whether verification is affected.

### 7.2 Dependency graph

Treat completed verification snapshots as nodes in an **account-specific chronological dependency graph**. An edge `A → B` means B used A's verified closing position and covered set as its baseline. Store the predecessor snapshot ID explicitly in `reconciliation_snapshot_dependencies` (Section 4.5) and in the snapshot payload (Section 4.4), not only an inferred date ordering (REC-002). Edges are same-account only and acyclic by construction (Section 4.5). Do not create cross-account dependency edges merely because two transactions share a FinancialEventId.

### 7.3 Invalidation algorithm

1. Identify all directly affected completed snapshots from transaction membership, opening position, or altered historical balance effect.
2. Traverse the transitive closure of their downstream dependency edges **for the affected account only**, using the recursive traversal below (REC-004).
3. Mark each reached session's **current verification state** as `NeedsReverification` in `reconciliation_verification_state`, while preserving immutable original evidence. Do not edit snapshots and do not add ReconciliationSession lifecycle statuses (REC-003, REC-004).
4. Show the affected session list and consequences to the user **before** correction. Require explicit acknowledgment. Preview and acknowledgment run outside the write transaction (REC-006).
5. On execution, reload and revalidate revisions and the impact graph inside the write transaction. If the graph changed after acknowledgment, request renewed acknowledgment. Then atomically persist the financial correction, audit, verification-state changes and affected clearance changes (REC-006).
6. Reverify affected sessions in **predecessor order**. Each reverification appends a new immutable snapshot that references the currently valid predecessor; original snapshots remain accessible as historical evidence (REC-005). The reverification must recheck RIF-003 uniqueness before it sets `Valid`.

Recursive traversal for the affected account (REC-004):

```sql
WITH RECURSIVE downstream(snapshot_id) AS (
  SELECT value FROM json_each(?1)
  UNION
  SELECT d.snapshot_id
  FROM reconciliation_snapshot_dependencies AS d
  JOIN downstream AS w ON d.predecessor_snapshot_id = w.snapshot_id
)
SELECT DISTINCT r.session_id
FROM downstream AS w
JOIN reconciliation_revisions AS r ON r.id = w.snapshot_id
WHERE r.account_id = ?2;
```

Here `?1` is a JSON array of directly affected snapshot IDs and `?2` is the affected account ID.

**Conservative rule:** if the system cannot prove an earlier change leaves a downstream verified baseline and membership unchanged, flag the downstream session as `NeedsReverification` rather than silently treating it as valid. Do not mark unrelated accounts invalid.

### 7.4 Reopening versus invalidation

- `Reopened` is a deliberate session lifecycle transition enabling correction of that session.
- `NeedsReverification` means previously completed evidence is no longer authoritative for current verification. The historical session can still have a completed snapshot; it is not erased or retroactively rewritten.
- `Abandoned` is permitted for an unfinished/reopened working session as defined by the domain workflow, but it never creates new verified evidence or erases old snapshots.
- A downstream session may remain historically `Completed` while its current verification state is `NeedsReverification`; it must not be presented as currently verified.

**Schema resolution (AMD-P1-BLOCKERS-001):** the mutable `reconciliation_verification_state` table (Section 4.3) and the immutable predecessor dependency table (Section 4.5) are adopted. Reverification writes the new snapshot and dependency row, then upserts the verification state to `Valid`, inside one transaction that rechecks RIF-003.

## 8. Clearance state and history

- `Uncleared`: not confirmed against statement evidence.
- `Cleared`: selected as cleared or matched in an in-progress session, but not yet completed verification.
- `Reconciled`: currently associated with a valid completed verification, subject to current verification condition.

On reopening/invalidation, do not simply delete membership or reset all transactions. Recompute current clearance from active session membership and valid completed verification, preserving earlier immutable snapshots. A transaction formerly reconciled in a session now marked `NeedsReverification` may display a distinct **verification warning** even if its stored clearance remains Reconciled pending controlled state transition. Avoid contradictory UI labels by deriving effective clearance/verification display from both status and current verification state.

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
8. A statement row cannot be matched to a transaction from another account (composite FK `(transaction_id, account_id)` and application validation; RIF-001, RIF-005).
9. A member cannot reference a statement entry from a different session (composite FK `(session_id, entry_id)`; RIF-002, RIF-005).
10. One transaction cannot belong to two currently valid Completed sessions for the same account; `Valid` status is evaluated per RIF-003 (application validation with the cross-session uniqueness check; RIF-004).
11. Manual statement completion without imported statement rows preserves explicit membership and does not invent row-level matches.

### Historical integrity and concurrency

12. Correction to a completed member requires impact acknowledgment; original snapshot remains immutable.
13. Earlier balance-affecting correction marks all downstream dependent sessions for the same account as `NeedsReverification`, traversed in dependency order (REC-004, REC-005).
14. Unrelated account reconciliation remains valid.
15. Category-only edit is audited and assessed; it does not automatically imply a changed statement balance.
16. Concurrent transaction/session edit after acknowledgment causes revalidation failure and no partial commit.
17. Failure while appending snapshot rolls back status and clearance changes.
18. Reopening then recompleting creates a new snapshot; previous completed evidence remains queryable.
19. Abandoned in-progress session does not create verified balance.
20. Uncertain commit result is verified by stable snapshot/session identity before retry.

### Reconciliation amendment scenarios (AMD-P1-BLOCKERS-001, Section 9.3)

21. One statement entry matches multiple same-account gross movements whose signed sum equals the statement amount; both gross transactions remain members.
22. Wrong-account transaction membership and cross-session entry membership are rejected by composite FKs and application validation.
23. Correction to an earlier completed member invalidates all downstream dependent snapshots for that account only; unrelated accounts remain `Valid`.
24. Historical completed snapshot remains immutable: UPDATE and DELETE on `reconciliation_revisions` and `reconciliation_snapshot_dependencies` are rejected by triggers; new reverification appends a new snapshot and dependency row.
25. Inserting a dependency whose predecessor belongs to another account, or does not precede the snapshot, is rejected; no edge is inferred from statement dates or a shared FinancialEventId.
26. Preview and acknowledgment occur outside the write transaction; execution revalidates the impact graph and requests renewed acknowledgment if it changed.
27. First-statement partial history records an explicit coverage boundary and completeness label; an unselected cleared movement is excluded from the cleared balance; a nonzero difference blocks completion with no automatic balancing adjustment.

**Integration tests** run against real SQLite and verify foreign keys, membership uniqueness, transaction rollback, immutable snapshots, revision checks, graph propagation and migration compatibility. **Domain tests** exercise signed arithmetic, matching eligibility and dependency traversal without SQLite or WPF.

## 12. Design dependencies and amendments

| ID | Required resolution | Owner | Status |
|---|---|---|---|
| REC-DEP-01 | Add current verification state and explicit snapshot predecessor dependency to schema | DESIGN-003 amendment | Resolved in DESIGN-006 (REC-003, REC-002); DESIGN-003 incorporation pending |
| REC-DEP-02 | Enforce same-session statement entry membership and same-account transaction membership | DESIGN-003 + DESIGN-004 | Resolved in DESIGN-006 (RIF-001, RIF-002, RIF-005); DESIGN-003/004 incorporation pending |
| REC-DEP-03 | Define stable snapshot JSON structure and schema version | DESIGN-003 + DESIGN-006 | Resolved in DESIGN-006 (REC-001, REC-008, Section 4.4); DESIGN-003 incorporation pending |
| REC-DEP-04 | Decide whether statement-entry amounts are optional in manual reconciliation and how entered rows are validated | Reconciliation use-case design | Open |
| REC-DEP-05 | Formalize baseline coverage when the first tracked statement begins after opening date and historical data is partial | Reconciliation use-case design | Resolved in DESIGN-006 (REC-008); DESIGN-003/004 incorporation pending |
| REC-DEP-06 | Integrate pending transfer and import duplicate review without conflating statement matching | DESIGN-007 | Open |

**Adopted resolution (AMD-P1-BLOCKERS-001):** the explicit snapshot dependency graph and mutable verification-state record are adopted (REC-002, REC-003). This replaces inference of downstream dependencies from statement dates.

## 13. Acceptance gate and change control

- [x] Statement matching algorithm, including one-to-many gross movements, specified.
- [x] Exact signed reconciliation arithmetic and outstanding-transaction behavior specified.
- [x] Completion, membership, clearance and immutable snapshot rules specified.
- [x] Reopening and downstream invalidation algorithm specified (AMD-P1-BLOCKERS-001 REC-004–006).
- [x] Edge cases, failure outcomes and verification tests specified.
- [ ] Project owner records final integrated DESIGN-006 approval.

**Revision history:** v1.0, January 1, 2027: consolidated reconciliation algorithm specification. v1.1, January 1, 2027: incorporated AMD-P1-BLOCKERS-001 REC-001–008 and RIF-001–006 (immutable snapshot schema, predecessor dependency graph, verification state, membership constraints, traversal and scenarios 21–27). Final approval not recorded.
- [ ] REC-DEP-04 and REC-DEP-06 resolved before reconciliation implementation; REC-DEP-01, -02, -03 and -05 incorporated into DESIGN-003/004 before implementation.
- [ ] DESIGN-003/004 amendments incorporated where required.

**Proposed approval statement:** I approve DESIGN-006 as the authoritative reconciliation matching and downstream invalidation design baseline, subject to the listed schema and use-case dependencies. This approval does not authorize implementation.

**Revision history:** v1.0, January 1, 2027: consolidated reconciliation algorithm specification. v1.1, January 1, 2027: incorporated AMD-P1-BLOCKERS-001 REC-001–008 and RIF-001–006 (immutable snapshot schema, predecessor dependency graph, verification state, membership constraints, traversal and scenarios 21–27). Final approval not recorded.
