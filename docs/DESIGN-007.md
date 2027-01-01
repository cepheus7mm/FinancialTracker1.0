# Financial Tracker 1.0
# DESIGN-007: CSV Import Mapping, Interpretation, and Duplicate Detection

| Field | Value |
|---|---|
| Document ID | DESIGN-007 |
| Version | 1.0 consolidated design draft |
| Status | Complete draft for integrated approval |
| Date | January 1, 2027 |
| Authority | Project Owner |
| Governing documents | Conceptual Design (CD-004, CD-010, CD-016, FIN-005, FRD-IMP-001–015); HLD-001 v2.1; DESIGN-002 through DESIGN-006; IMP-001; SES-001 |
| Implementation authorized | **No** |

## 1. Purpose and boundaries

Specify an account-targeted CSV import workflow that maps institution-specific columns to normalized candidate values, interprets account movement direction, proposes financial classification only when justified, identifies potential duplicates and linked transfers, supports explicit user review, and commits accepted records atomically with immutable provenance. **CSV format does not define economic meaning.** Imported and manually entered transactions obey the same approved Domain invariants.

This is a **detailed design**, not code. It does not authorize CSV parsers, SQL migrations, repositories, UI implementation or financial workflows. A mapping profile is a configuration record, not an AccountTransaction or a new domain financial aggregate.

## 2. Approved requirements and design decisions

**Functional baseline:** FRD-IMP-001–006 (reference numbers, duplicate review, original provenance) and the approved import-mapping amendment FRD-IMP-007–015 (mapping, signed/separate debit-credit formats, direction rules, source types, preview, reusable profiles, ambiguity handling). CD-004 requires multiple institution formats, preview and review, provenance and source-independent financial rules. FIN-005 makes TransactionDate the budget date while retaining PostingDate when supplied.

| ID | Proposed detailed-design decision |
|---|---|
| IM-001 | Separate **parse → map → normalize → interpret → analyze → review → commit**. No financial records are written before commit. |
| IM-002 | Select a target Account before interpretation. Source amount direction is defined relative to that account, not assumed from a bank's words alone. |
| IM-003 | Store reusable named, versioned mapping profiles independent of batches and transactions. Changes create a new profile version; prior batch provenance remains reproducible. |
| IM-004 | Support signed amount, separate debit/credit columns, and unsigned amount plus source type/direction indicator. Contradictions are errors, not silent precedence choices. |
| IM-005 | Normalize money to exact nonnegative Money and explicit AccountMovementDirection; reject invalid precision, overflow, unknown date and conflicting source signals. |
| IM-006 | Source direction never automatically establishes Income/Expense. Classification rules may **suggest** economic treatment; unresolved treatment requires review. |
| IM-007 | Duplicate detection produces **candidates and reasons**, never a silent deletion or hard uniqueness rule based on date/amount/reference alone. |
| IM-008 | Preserve raw source row, original reference, source identifiers, mapping profile/version and accepted transaction linkage separately from editable fields. |
| IM-009 | Support selective acceptance of valid rows; each accepted FinancialEvent is atomic. Pending unmatched transfers remain explicitly pending without fabricated counterparts. |
| IM-010 | On reimport, present existing source links and possible matches; never silently overwrite user corrections or create a second financial movement. |
| IM-011 | Maintain deterministic row identity within a batch and stable user decisions; cancellation and retry cannot silently duplicate accepted records. |
| IM-012 | Import preview distinguishes mapping/normalization errors, missing classification, possible duplicates, transfer candidates, valid accepted records and rejected/skipped records. |

## 3. Import concepts and contracts

| Concept | Responsibility |
|---|---|
| `ImportProfile` | Named reusable mapping for one source layout/interpretation convention; optionally associated with an institution or target account |
| `ImportProfileVersion` | Immutable snapshot of column assignments, date/amount conventions, value maps and rule version |
| `ImportBatch` | One file import attempt, target account, profile/version, source identity and lifecycle |
| `SourceRow` | Original row number, raw values, optional source transaction ID, original reference and parsing diagnostics |
| `NormalizedCandidate` | Validated transaction date, optional posting date, Money magnitude, movement direction, description and reference |
| `ClassificationSuggestion` | Optional proposed TransactionKind/FinancialComponents and rationale, never inferred solely from sign |
| `DuplicateCandidate` | Existing transaction or imported row that may represent same source activity, with evidence and conflicts |
| `ImportDecision` | User action per row: accept, skip, reject, correct, classify, link/match or retain for review |
| `ImportCommitGroup` | One complete event and associated transactions/components, audit/provenance links and expected revisions |

**Identity:** batch row identity is `(ImportBatchId, SourceRowNumber)` plus a stable row ID. Source transaction identifiers are not assumed globally unique; they are interpreted in a scoped source/account context. A file hash is useful for detecting exact reimports, but is not proof that every row is a duplicate.

**Profile lifecycle:** `Active` or `Archived`; editing creates a new immutable version. Batch provenance references the exact profile version used, even if the profile is later renamed or retired. No user profile change retroactively reinterprets accepted transactions.

## 4. CSV parsing and source preservation

1. Accept user-selected local CSV; operate offline. Never transmit source records to an external service.
2. Detect or allow explicit selection of text encoding, delimiter, quote/escape convention, header presence, and date/number locale. Treat detection as a proposal and preview the result.
3. Correctly handle quoted delimiters, embedded line breaks, escaped quotes, blank cells, BOM and variable column count. Reject malformed records with row-level diagnostics; do not shift subsequent columns silently.
4. Preserve original header labels, source row number, raw field values, original date/amount/reference strings and parsing decisions. Avoid unnecessary retention of a second full-file copy if row-level provenance suffices, but keep enough for audit and reimport review.
5. Do not interpret formulas, execute spreadsheet expressions or evaluate CSV content as code. Treat all source values as untrusted text.
6. Apply resource limits and cancellation for large files; progress reporting is an Application concern, not a Domain or WPF dependency in the parser.

**Proposed parsing defaults:** comma delimiter, header row, UTF-8, invariant strict CSV quoting; allow user override. These are defaults, not assumptions about an institution's file. Exact maximum file/row sizes are an implementation configuration to be tested, not fabricated as a functional requirement.

## 5. Column mapping model

### 5.1 Supported target fields

| Target | Source mapping | Rule |
|---|---|---|
| TargetAccountId | Selected in workflow | Required; not inferred solely from CSV text |
| TransactionDate | Source date column or explicit fallback from sole available posting date | Required before commit; FIN-005 controls budget period |
| PostingDate | Optional source date column | Retained independently where available |
| Description | Optional source description/payee column(s) | May concatenate explicitly mapped fields with a documented separator |
| Amount | Signed amount, debit/credit pair, or unsigned amount column | Required nonnegative magnitude after normalization |
| AccountMovementDirection | Sign, debit/credit column or mapped type/direction value | Required; no silent ambiguity |
| ReferenceNumber | Optional source check/reference column | TEXT, preserve leading zeros; not unique |
| SourceTransactionId | Optional institution-provided identifier | Provenance/matching aid, not a domain transaction ID |
| SourceType | Optional source code/description | May inform direction and explicit classification suggestion |
| SourceCategory | Optional source category label | May suggest category, never automatically override domain rules |
| Other source fields | Unmapped raw provenance | Retained as source evidence; not silently mapped to financial properties |

### 5.2 Mapping validation

- Required target values must have exactly one unambiguous derivation. Multiple source columns may be combined only through an explicit transformation rule.
- Mapping to an absent header or invalid column index is rejected.
- Reused source columns are permitted only when the configured transformations are compatible (for example, one type column informs direction and suggestion).
- A profile must declare the amount mode, direction convention, date formats, decimal/thousands separators, empty-value treatment and known source-type mapping values.
- A preview must display **source field → target property → normalized result** and surface ambiguous/unknown values before commit.
- A mapping profile can be applied to multiple accounts only if its account-specific conventions are compatible; otherwise clone/version or override explicitly.

## 6. Amount and direction normalization

**Rule:** `AccountTransaction.Amount` is a nonnegative magnitude; `AccountMovementDirection` is independently Increase/Decrease. Money uses USD initially, at most two decimal places, exact signed 64-bit-cent persistence limits. No binary floating-point conversion, implicit rounding or acceptance of fractional cents.

### 6.1 Signed amount mode

Given a single amount column, the profile explicitly declares one of:

- `PositiveMeansIncrease`: positive → Increase; negative → Decrease.
- `PositiveMeansDecrease`: positive → Decrease; negative → Increase.

Magnitude is absolute source amount. Zero is valid Money but a zero-movement transaction may require review based on the approved transaction use case; do not fabricate an economic effect. Parentheses, currency symbols and separators are accepted only if the profile's declared parser supports them.

### 6.2 Separate debit/credit columns

The profile explicitly maps source columns to `Increase` and `Decrease` (not blindly assuming institution terminology). Exactly one nonzero side is ordinarily allowed. Both populated nonzero sides, negative values in an unsigned debit/credit convention, or incompatible signs are flagged for review; do not net them into one amount automatically. A row with both sides blank is invalid as a monetary transaction unless an approved nonfinancial row type is explicitly skipped.

### 6.3 Unsigned amount plus type indicator

A type/value map associates exact normalized source tokens (for example `Deposit`, `Withdrawal`) with Increase or Decrease. Unknown values require review. Case/whitespace normalization may be configured; preserve original tokens. Conflicting type and sign signals cause an error, not a silent override.

### 6.4 Date and text rules

Dates are parsed using explicit profile formats/culture, not machine locale guessing. Ambiguous dates such as `01/02/2027` require a declared interpretation. If only one date exists, use it initially as TransactionDate and retain the source's original label/value; PostingDate remains optional. Reference numbers remain strings (`001025` stays `001025`). Description and category text are never executed as commands or SQL.

## 7. Financial interpretation and classification

**Separate three questions:** (1) what did the source say, (2) how did this account move, (3) what economic treatment explains the movement? Only (1) and (2) can usually be determined from CSV layout alone.

### 7.1 Classification policy

- A deposit/increase is not automatically Income; it may be transfer, refund, adjustment or liability-related.
- A withdrawal/decrease is not automatically Expense; it may be transfer, credit-card payment, investment principal, liability principal or escrow.
- Optional source-type and category maps may produce **suggestions** with explicit rationale and confidence state (`ExplicitRule`, `Ambiguous`, `Unclassified`). No invented numerical probability or opaque automatic classifier is required.
- A proposed Expense/Income component requires a compatible category or explicit Uncategorized treatment under DESIGN-002. A financial transaction cannot be committed with missing required components.
- Category suggestions must respect active category identity, type and historical rules. An unmatched institution category label does not create a new category without an authorized user action.
- Classification corrections in preview change the normalized candidate, not the preserved source row.
- Transfers, credit-card payments, investment activity and adjustments must pass DESIGN-005 event validation; import mapping cannot bypass it.

### 7.2 Example

A checking CSV row of `+500.00` maps to Money `$500.00` and AccountMovementDirection Increase. Its economic classification remains `Unclassified` until the user identifies salary income, an internal transfer, a refund or another valid treatment. No budget income is created merely from the positive sign.

## 8. Duplicate and reimport analysis

**Objective:** identify potentially repeated source activity without rejecting legitimate transactions. The matcher returns evidence and a review disposition, not a financial decision.

### 8.1 Candidate search

Search scoped to target AccountId and eligible historical/active transactions, plus accepted and pending rows of the current or prior import batches. Compare available:

1. Stable source transaction identifier in the same institution/account/source namespace, if present.
2. Existing provenance link to the exact source row/batch or prior accepted source identifier.
3. Exact amount magnitude and AccountMovementDirection.
4. TransactionDate and PostingDate, allowing configurable date tolerance for candidate discovery.
5. Original and current reference/check number, preserving leading zeros and reporting differences.
6. Description/payee normalization as supporting evidence, never sole proof.
7. Source file/row fingerprint and profile version, to recognize exact reimports without assuming same-value rows are identical.

**No universal duplicate key:** date + amount, even with matching reference, does not prove duplication. A repeated institution ID may be strong evidence but still requires source-scope validation and handling of corrections/reversals.

### 8.2 Suggested review statuses

- `AlreadyLinked`: exact source provenance already linked to an accepted transaction; prevent duplicate commit by stable linkage, show existing transaction.
- `StrongCandidate`: multiple independent attributes align; user reviews before linking/skipping.
- `AmbiguousCandidates`: more than one plausible existing transaction; user chooses or keeps separate.
- `DistinctEvidence`: different reference numbers or other strong distinguishing data; do not auto-reject.
- `NoCandidate`: no plausible existing match; still subject to classification and event validation.

These are **analysis states**, not domain transaction lifecycle statuses. The matcher must preserve reasons and conflicting evidence for user inspection.

### 8.3 Same-day check scenario

Two checks in one account on December 15 for `$250.00` with references `1025` and `1026` remain separate valid candidates. A duplicate detector may note date/amount similarity but **must not** discard either. Reference numbers are not globally unique and can be missing or corrected.

### 8.4 Reimport after correction

An imported reference `001025` may be edited to display `1025`. Original source reference and link remain unchanged. Reimport must find the prior provenance and present it as previously accepted; it must not overwrite the edited transaction or create a second movement silently. A corrected amount/date may differ from source while retaining stable TransactionId and immutable audit history.

## 9. Transfer and linked-event matching

- A potential internal transfer is **not** established solely by opposing amounts. Candidate search may consider source/destination account, date proximity, equal magnitude, references, descriptions and already linked event identities.
- A completed internal transfer requires both Financial Tracker accounts and linked movements with correct directions and equal magnitudes, committed atomically (FIN-004, DESIGN-005).
- If an imported movement has no confirmed counterpart, keep it financially effective under a `Pending` event where approved; do not fabricate a destination entry or count it as ordinary income/expense.
- If the counterpart already exists, link/reconcile through an authorized workflow after validating both records and preserving their original identities/provenance. Do not add another copy.
- Credit-card payments are linked cash and liability movements; the original purchases remain expenses. The importer must not classify payment withdrawals as new expenses.
- Transfers across different statement periods remain linked events but are reconciled independently per account under DESIGN-006.

**Boundary:** candidate scoring and final linkage require explicit user review in ambiguous cases. A future automated matching rule may be approved separately, but no heuristic can bypass event invariants.

## 10. Preview, review and selective acceptance

### 10.1 Preview columns and actions

Present source row number, source date/description/amount/reference, normalized TransactionDate/PostingDate, Money, direction, suggested TransactionKind/category/components, duplicate/transfer indicators, errors and current decision. Users can inspect source-to-target mapping and correct editable candidate fields without altering source provenance.

**Actions:** select profile, edit mapping, reparse, classify/category, mark as transfer candidate, inspect possible duplicate, accept, skip, reject, retain pending and bulk-apply only safe shared decisions. A bulk action must not conceal per-row errors or silently accept conflicting candidates.

### 10.2 Row states

`Parsed`, `MappingError`, `NormalizationError`, `NeedsClassification`, `NeedsDuplicateReview`, `NeedsTransferReview`, `Ready`, `Accepted`, `Skipped`, `Rejected`, `PendingReview`. These are workflow states; map to DESIGN-003's persisted `Pending/Accepted/Skipped/Rejected` disposition with an additional reason/detail record as needed. Do not overload AccountTransaction lifecycle or FinancialEventStatus.

### 10.3 Partial acceptance

An import session may contain valid rows and review-needed rows simultaneously. Users may commit the valid subset while leaving others pending. Every accepted event is atomic, including its transactions/components, provenance links and audit. One invalid row must not force rejection of unrelated valid rows, but a multi-row event must commit as a complete validated group.

### 10.4 Commit algorithm

1. Freeze selected row decisions and their expected profile version; validate normalized values and required classification.
2. Group selected rows into independent events, including linked transfers/card payments where resolved.
3. Outside the write transaction, evaluate any reconciled corrections or user acknowledgments.
4. Begin DESIGN-004 Unit of Work; reload target account, existing matches, event links, relevant revisions and source-row dispositions.
5. Re-run duplicate/provenance guards and DESIGN-005 validation on fresh data. If an accepted row has become stale or ambiguous, abort that event group for review.
6. Insert/update FinancialEvent, AccountTransaction, FinancialComponents, related activity where authorized, immutable audit, source links and batch disposition **in the same transaction**.
7. Commit once; report committed event/transaction IDs and rows left pending. If commit outcome is unknown, read back by stable row/event IDs before retry.
8. Never silently change a previously accepted transaction during reimport.

## 11. Profile and provenance persistence amendment

DESIGN-003 currently defines `import_batches`, `imported_rows` and `import_transaction_links` but **does not** persist reusable mapping profiles or their versions. The following schema extension is proposed, not authorized migration DDL:

| Table | Key fields and constraints |
|---|---|
| `import_profiles` | `id` GUID PK, name, optional institution/account scope, lifecycle, current_version, revision |
| `import_profile_versions` | `(profile_id, version)` composite PK, immutable mapping JSON, parser convention JSON, value-map JSON, created_at, configuration schema version |
| `import_batches` amendment | nullable `profile_id` and `profile_version` composite FK, target_account_id FK, source file fingerprint, parser version, import status |
| `imported_rows` amendment | raw field JSON or stable raw CSV row, normalized candidate snapshot/version, analysis reasons, original source identifiers and row disposition history as needed |
| `import_decisions` (if needed) | stable row ID, decision version, action, timestamp and user-visible reason; immutable decisions when used as audit evidence |

**Constraints:** profile versions are immutable once referenced; batch references the exact version used; original row data and accepted links are not overwritten by later mapping edits; JSON is versioned and validated; financial mutations and provenance commit atomically. Exact SQL and migration order require a controlled DESIGN-003 amendment. DESIGN-004 should add focused `IImportProfileRepository`/provenance operations only when an approved import workflow needs them.

## 12. Security, errors and operational behavior

- Import files are untrusted. Validate size, encoding, column count, quoting, dates, amounts and unexpected control characters. Do not execute formulas, scripts or SQL from CSV cells.
- Operate locally under Windows account/file security. Source rows, profile rules and diagnostic logs may contain sensitive financial information; minimize logs and protect backup/export.
- Expected failures are explicit: invalid format, mapping error, unknown type, conflicting amount signals, missing classification, duplicate ambiguity, transfer review, concurrency conflict, cancellation, database failure, uncertain commit outcome.
- Long parsing/analysis operations support cancellation and progress without blocking WPF; cancellation before commit leaves no partial event; after confirmed commit it must not be reported as rollback.
- Do not introduce external CSV libraries, automatic bank connections, cloud services, ORM or AI classification without separately approved necessity.

## 13. Verification inventory

| ID | Scenario | Expected result |
|---|---|---|
| IMP-TEST-01 | Signed `-150.00`, negative means Decrease | Money 150.00, Decrease; no automatic Expense |
| IMP-TEST-02 | Debit 150, Credit blank | Correct mapped direction; exact amount |
| IMP-TEST-03 | Type `Withdrawal`, unsigned 150 | Direction per explicit type map; classification unresolved |
| IMP-TEST-04 | Positive checking deposit 500 | Increase; not automatically Income |
| IMP-TEST-05 | Profile reused for same layout | Mapping prefilled; version preserved in batch |
| IMP-TEST-06 | Ambiguous amount columns | Error/review; no silent commit |
| IMP-TEST-07 | Two same-day same-amount checks 1025/1026 | Both retained; no automatic rejection |
| IMP-TEST-08 | Original `001025`, edited `1025`, reimport | Original preserved; no overwrite or duplicate |
| IMP-TEST-09 | Sole date column labeled Posted | Used as TransactionDate fallback with source provenance |
| IMP-TEST-10 | Ambiguous `01/02/2027` without declared format | Mapping validation error |
| IMP-TEST-11 | Both debit and credit nonzero | Conflict flagged; not silently netted |
| IMP-TEST-12 | Fractional cent or 64-bit-cent overflow | Rejected without rounding |
| IMP-TEST-13 | Quoted commas, newlines, escaped quotes | Parsed into correct columns |
| IMP-TEST-14 | Missing optional reference | Valid candidate; absence not duplicate proof |
| IMP-TEST-15 | Pending imported transfer | No fabricated counterpart; pending visible |
| IMP-TEST-16 | Existing transfer counterpart | Link after review, no duplicate movement |
| IMP-TEST-17 | Card payment withdrawal | No duplicate ordinary Expense |
| IMP-TEST-18 | Valid and invalid rows in one batch | Valid subset commits, others remain reviewable |
| IMP-TEST-19 | Failure on second event write | Entire event/provenance rolled back |
| IMP-TEST-20 | Reimport exact source row after accepted commit | Existing link detected; no duplicate commit |
| IMP-TEST-21 | Profile changed after previous import | Prior batch still references old immutable version |
| IMP-TEST-22 | Concurrent correction during review | Fresh revalidation prevents stale overwrite |
| IMP-TEST-23 | Cancellation before commit | No financial writes; source review state retained as designed |
| IMP-TEST-24 | Unknown commit outcome | Read-back verifies before any retry |

**Test boundaries:** parser/normalizer/profile tests run without SQLite; domain classification/event validation uses DESIGN-005 validators; persistence and atomicity tests run against actual SQLite with DESIGN-004 Unit of Work; WPF tests verify preview, mapping, keyboard review and error presentation. Verify that imported and manual entry produce equivalent domain financial effects for the same interpreted event.

## 14. Dependencies and remaining decisions

| ID | Decision/dependency | Resolution path |
|---|---|---|
| IMP-DEP-01 | Profile/version and batch provenance tables absent from DESIGN-003 | Controlled DESIGN-003 amendment |
| IMP-DEP-02 | Profile repository and batch/row atomic contracts | DESIGN-004 amendment before import coding |
| IMP-DEP-03 | Exact source-type classification suggestion matrix | Define per-profile explicit rule representation; do not assume sign = economic kind |
| IMP-DEP-04 | Pending transfer provisional reporting and counterpart resolution | DESIGN-005 and related use cases |
| IMP-DEP-05 | Reconciliation matching of imported rows | DESIGN-006; do not conflate duplicate detection with statement matching |
| IMP-DEP-06 | Profile auto-detection and CSV parser limits | Implementation detail requiring explicit acceptance tests, not speculative heuristics |
| IMP-DEP-07 | Imported source IDs and cross-file scope | Define institution/account namespace per profile and validate uniqueness evidence |

**Recommended minimum first implementation:** explicit account selection, manual mapping, saved profile, signed and debit/credit formats, preview, manual classification, potential-duplicate review, selective atomic commit and provenance. Sophisticated automatic profile detection and classification are optional later refinements, not prerequisites to financial correctness.

## 15. Acceptance gate and handoff

- [x] Expanded FRD-IMP-007–015 scope included.
- [x] Parsing, mapping, direction interpretation and financial classification separated.
- [x] Signed/debit-credit/type-indicator normalization specified.
- [x] Reusable versioned profile and provenance contract specified.
- [x] Duplicate/reimport and transfer matching safeguards specified.
- [x] Preview, selective acceptance, atomic commit and failures specified.
- [x] Verification inventory and cross-design dependencies documented.
- [ ] Final integrated DESIGN-007 approval recorded by project owner.
- [ ] DESIGN-003 and DESIGN-004 import amendments approved before affected implementation.
- [ ] All Phase 1 design dependencies reviewed for Gate 1 closure.

**Implementation handoff:** IMP-001 AGENT-040 CSV parsing, AGENT-041 import analysis/duplicate detection, AGENT-042 import review and mapping presentation, AGENT-043 commit workflow; assignment boundaries may be split into smaller, verifiable increments after detailed design approval. No coding agent may invent a mapping, classification, duplicate or provenance rule outside approved contracts.

**Proposed approval statement:** I approve DESIGN-007 as the authoritative CSV import mapping, interpretation, duplicate review and commit design baseline, subject to its documented schema/repository dependencies. Approval does not authorize implementation.

**Revision history:** v1.0, January 1, 2027: expanded import design, incorporating FRD-IMP-007–015.
