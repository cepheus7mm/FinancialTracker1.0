# Financial Tracker 1.0
# DESIGN-004: Repository Contracts and Unit of Work

| Field | Value |
|---|---|
| Document ID | DESIGN-004 |
| Version | 1.1 consolidated design draft (amended by AMD-P1-BLOCKERS-001) |
| Status | Approved |
| Date | January 1, 2027 |
| Governing documents | Conceptual Design; HLD-001 v2.1; DESIGN-002; DESIGN-003; IMP-001; SES-001; AMD-P1-BLOCKERS-001 |
| Implementation authorized | **No** |

## 1. Purpose and authority

Define the **Application-facing persistence contracts** and transaction ownership for Financial Tracker 1.0. This document specifies responsibilities, interfaces in conceptual C# form, persistence boundaries, concurrency, failure semantics and verification. It does **not** implement repositories, SQL, migrations or financial workflows.

The approved baseline is C#/.NET 10, WPF, SQLite, direct ADO.NET (`Microsoft.Data.Sqlite`), focused repositories, explicit Unit of Work, and constructor injection. The Domain project has no persistence dependency. The Application project may depend on Domain; Infrastructure implements Application-defined ports and may depend on Application and Domain. WPF assembles dependencies at the composition root.

**Precedence:** approved domain and HLD contracts control. AMD-P1-BLOCKERS-001 (approved) resolves PREC-001–010, EVT-001–008, LIA-001–007, REC-001–008, RIF-001–006 and IMP-001–008; this document integrates their persistence contracts. DESIGN-003 is the physical schema and must be revised to the amendment's reference DDL (amendment Section 10) before affected repositories are implemented; a repository implementation must not silently decide any unresolved physical constraint. DESIGN-005, DESIGN-006 and DESIGN-007 own their respective business algorithms and adopt the corresponding amendment decisions.

### 1.1 Integrated persistence and validation boundaries

Persistence contracts follow the responsibility split in AMD-P1-BLOCKERS-001 Section 8:

| Concern | SQL/Infrastructure | Domain/Application |
|---|---|---|
| Quantity/price | Canonical TEXT columns, strict mapping | 8-place scale, exact arithmetic, rounding, overflow |
| Face denomination | INTEGER cents, conditional CHECK | Price convention, currency, controlled edits |
| Event membership | Event/account/component FKs and association tables | Exact component sum, event subtype, directions and nonoverlap |
| Liability/escrow | Association FKs, no duplicate balance column | Correct principal/escrow linked movements and net worth |
| Reconciliation | Composite membership FKs, immutable snapshots, verification state | Same-account graph, zero difference, invalidation and acknowledgment |
| Import profiles | Versioned JSON tables, batch FK and immutable history | Mapping interpretation, duplicate review, selective event commit |
| Audit/concurrency | Revision columns, immutable revision storage, shared transaction | Expected revisions, full before/after, acknowledgment and retry safety |

Neither layer substitutes for the other: a CHECK or foreign key does not prove a financial rule, and a validator does not replace a database constraint. Domain validators receive explicit data and never query SQLite. No independently authoritative totals are persisted; current balances, holding quantities, budget actuals, parent totals and net worth remain calculated.

## 2. Design decisions

| ID | Decision |
|---|---|
| RC-001 | Use **focused, purpose-specific repositories**, not `IRepository<T>`, generic CRUD, ORM, or a unit-of-work framework. |
| RC-002 | Define repository interfaces and transaction coordination ports in **Application**, implementations in **Infrastructure**. Domain entities have no repository dependencies. |
| RC-003 | Every write workflow obtains **one Unit of Work** and shares its connection and database transaction across all involved repositories. |
| RC-004 | Read-only queries use dedicated query interfaces returning immutable application read models where appropriate; no tracked entities or lazy loading. |
| RC-005 | A Unit of Work has a single owner, explicit completion and rollback/disposal semantics. It is not a singleton and is not retained by a ViewModel. |
| RC-006 | Expected entity revision is mandatory for updates, voids/restores and other corrections; stale revisions produce a concurrency conflict, never last-write-wins. |
| RC-007 | Repository persistence never bypasses domain validation; application orchestration validates cross-aggregate invariants before commit and revalidates after user acknowledgment. |
| RC-008 | Related financial records, reconciliation changes and audit snapshots commit **atomically**. No success is reported before commit. |
| RC-009 | Repository interfaces return explicit not-found/conflict outcomes where normal, and surface unexpected database failures as infrastructure failures without exposing SQL details to WPF. |
| RC-010 | SQL remains parameterized; money maps to exact signed INTEGER cents; investment decimals map to canonical TEXT; GUID/date/enum conversion is explicit and checked. |
| RC-011 | Cancellation is accepted at asynchronous I/O boundaries where supported; cancellation after commit must not be reported as rollback. |
| RC-012 | Do not add speculative repository interfaces, bulk operations, caches or cross-repository abstractions without an actual use case. |
| RC-013 | Association, reconciliation-verification and import profile/provenance ports are feature-scoped, expose only approved operations and carry no base repository. |
| RC-014 | Impact previews and acknowledgments run outside the write transaction; expected revisions are checked after acknowledgment and immediately before writes, and a changed impact set requires renewed acknowledgment. |
| RC-015 | Completed reconciliation snapshots, dependency edges, import decisions and profile versions are append-only; corrections and reverification append new records. |
| RC-016 | Each financially significant write carries a stable operation identity; an unknown commit outcome is resolved by read-back before any retry, and success is never reported unconfirmed. |

## 3. Repository catalog and ownership

The following is the **target contract inventory**, not a mandate to implement all interfaces at once. Implement each port with its first approved workflow.

| Port | Aggregate or query responsibility | Main operations |
|---|---|---|
| `IAccountRepository` | Account configuration, lifecycle and opening state | Get by ID, add, update expected revision; load owner/institution history |
| `IFinancialEventRepository` | Lightweight event identity and lifecycle | Get, add, update expected revision |
| `IAccountTransactionRepository` | Transaction with owned FinancialComponents | Get complete aggregate, add, replace via validated correction, void/restore with revision check |
| `ICategoryRepository` | Category configuration and effective-dated parent history | Get, add, update, load hierarchy as-of |
| `IBudgetRepository` | Budget versions, allocations and frozen hierarchy | Get version, list year versions, add draft, publish atomically |
| `ISecurityRepository` | Security metadata | Get, add, update |
| `IInvestmentHoldingRepository` | Holding identity and bucket history | Get, add, update; load assignment as-of |
| `IInvestmentActivityRepository` | Activity-based quantity movements | Get, add, void/correct with expected revision; list as-of holding |
| `ISecurityValuationRepository` | Independent historical security prices | Append, latest eligible as-of, history |
| `IPhysicalAssetRepository` | Physical asset configuration, ownership | Get, add, update |
| `IPhysicalAssetValuationRepository` | Historical physical valuations | Append, latest eligible as-of, history |
| `IReconciliationRepository` | Session, membership and immutable verification revisions | Get complete session, create, update; append completed snapshot with its predecessor dependency and current verification state in the same scope |
| `ITransactionRevisionRepository` | Immutable transaction audit snapshots | Append, history; **no update/delete** |
| `IImportProvenanceRepository` | Original import batches/rows, immutable decisions and transaction links | Add batch with exact profile version or mapping snapshot and rows; append decision; link accepted records; retrieve batch with original values |
| `ILiabilityEscrowAssociationRepository` | Liability principal and escrow event associations (no balance) | Get associations for event; replace with event update in the same scope |
| `IReconciliationVerificationRepository` | Mutable verification state and account snapshot dependency edges | Get state; update state with expected revision; read account dependency edges for DESIGN-006 traversal |
| `IImportProfileRepository` | Named import profiles and immutable versions | Get profile; get version; add profile with initial version; append version with expected profile revision |
| `IAccountBalanceQuery` | Transaction-derived balance read model | Read as-of; never persist calculated total |
| `ITransactionRegisterQuery` | Filtered/paged transaction register | Query by account/date/status; optional category and reference filters |
| `IBudgetActualQuery` | Eligible component-based actuals | Read by period/category; no persisted actual totals |
| `IInvestmentPositionQuery` | Activity-derived holdings and valuations | Read as-of; no persisted quantity or account market total |

**Boundary:** read models can combine records efficiently without becoming domain aggregates. Reporting queries must preserve source dates, incomplete/stale flags, owner inclusion and double-counting rules. Their exact financial calculation algorithms belong to Domain and the applicable detailed design, not ad hoc SQL shortcuts.

## 4. Application-facing contract shapes

The following snippets are **illustrative contract signatures for review**, not production source code. `PersistenceResult`, `WriteOutcome`, `ExpectedRevision` and `IReadOnly...` types are cohesive contract concepts, not instructions to create a generic framework. Concrete naming and method granularity may be adjusted during a scoped implementation assignment without changing semantics.

```csharp
public interface IAccountRepository
{
    Task<Account?> GetAsync(AccountId id, CancellationToken cancellationToken);
    Task<WriteOutcome> AddAsync(Account account, CancellationToken cancellationToken);
    Task<WriteOutcome> UpdateAsync(Account account, long expectedRevision,
        CancellationToken cancellationToken);
}

public interface IAccountTransactionRepository
{
    Task<AccountTransaction?> GetAsync(TransactionId id,
        CancellationToken cancellationToken);
    Task<WriteOutcome> AddAsync(AccountTransaction transaction,
        CancellationToken cancellationToken);
    Task<WriteOutcome> SaveCorrectionAsync(AccountTransaction transaction,
        long expectedRevision, CancellationToken cancellationToken);
}

public interface ITransactionRevisionRepository
{
    Task AppendAsync(TransactionRevision revision, CancellationToken cancellationToken);
    Task<IReadOnlyList<TransactionRevision>> GetHistoryAsync(
        TransactionId transactionId, CancellationToken cancellationToken);
}
```

**SES-001 parameter limit:** where the approved coding standard permits no more than two method parameters, group identifiers, expected revision, filters and cancellation into cohesive immutable request objects. The signatures above express semantics only and **are not approved code templates**. For example, a `SaveCorrectionRequest` can contain aggregate, expected revision and contextual identifiers. Do not introduce a request class for every trivial call without need.

### 4.1 Unit of Work contract

Use an application-owned factory to create a bounded write scope. The scope exposes **repositories bound to the same transaction**, either as focused properties or through constructor-bound collaborators created by the factory. Do not mix a repository from another scope.

```csharp
public interface IFinancialUnitOfWorkFactory
{
    Task<IFinancialUnitOfWork> BeginAsync(CancellationToken cancellationToken);
}

public interface IFinancialUnitOfWork : IAsyncDisposable
{
    IAccountRepository Accounts { get; }
    IFinancialEventRepository Events { get; }
    IAccountTransactionRepository Transactions { get; }
    ITransactionRevisionRepository TransactionRevisions { get; }
    ILiabilityEscrowAssociationRepository LiabilityEscrowAssociations { get; }
    IReconciliationVerificationRepository ReconciliationVerification { get; }
    IImportProvenanceRepository ImportProvenance { get; }
    Task CommitAsync(CancellationToken cancellationToken);
}
```

The properties above illustrate the **first core-workflow subset**; they do not require a giant interface containing every future repository. Prefer a narrowly composed scope or feature-specific factory when the all-repository surface becomes unwieldy. **One scope = one transaction owner.** A disposed uncommitted scope rolls back. Commit is permitted once; later writes/commits fail explicitly. Disposal releases transaction and connection even after errors. Feature-specific scopes compose only the repositories their workflow needs; for example, import-profile maintenance runs in its own scope rather than inside event acceptance.

### 4.2 Read-only contracts

```csharp
public sealed record TransactionRegisterQuery(
    AccountId AccountId, DateOnly From, DateOnly Through,
    int Offset, int PageSize);

public interface ITransactionRegisterQuery
{
    Task<IReadOnlyList<TransactionRegisterRow>> ReadAsync(
        TransactionRegisterQuery query, CancellationToken cancellationToken);
}
```

Read models must include stable IDs and the dates/status needed to distinguish current from historical results. Paginate potentially large registers; use deterministic ordering (`TransactionDate`, then stable ID). Read operations do not hold a financial write transaction open during UI interaction.

### 4.3 Focused association, reconciliation state and import provenance contracts

The following are illustrative signatures for the ports added in Section 3. Each exposes only operations required by approved workflows; none is a base repository.

```csharp
public sealed record EventAssociationSet(
    EventId EventId,
    IReadOnlyList<LiabilityEventAssociation> Liability,
    IReadOnlyList<EscrowEventAssociation> Escrow);

public interface ILiabilityEscrowAssociationRepository
{
    Task<EventAssociationSet> GetForEventAsync(EventId eventId,
        CancellationToken cancellationToken);
    Task<WriteOutcome> ReplaceForEventAsync(EventAssociationSet associations,
        CancellationToken cancellationToken);
}

public sealed record ReconciliationVerificationState(
    ReconciliationSessionId SessionId,
    ReconciliationSnapshotId? CurrentSnapshotId,
    VerificationState State,
    long Revision);

public sealed record SnapshotDependencyEdge(
    ReconciliationSnapshotId SnapshotId,
    ReconciliationSessionId SessionId,
    ReconciliationSnapshotId? PredecessorSnapshotId);

public interface IReconciliationVerificationRepository
{
    Task<ReconciliationVerificationState?> GetStateAsync(
        ReconciliationSessionId sessionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<SnapshotDependencyEdge>> GetAccountDependencyEdgesAsync(
        AccountId accountId, CancellationToken cancellationToken);
    Task<WriteOutcome> UpdateStateAsync(ReconciliationVerificationState state,
        long expectedRevision, CancellationToken cancellationToken);
}

public interface IImportProfileRepository
{
    Task<ImportProfile?> GetAsync(ImportProfileId id, CancellationToken cancellationToken);
    Task<ImportProfileVersion?> GetVersionAsync(ImportProfileId id, int version,
        CancellationToken cancellationToken);
    Task<WriteOutcome> AddAsync(ImportProfile profile, ImportProfileVersion initialVersion,
        CancellationToken cancellationToken);
    Task<WriteOutcome> AppendVersionAsync(ImportProfile profile,
        ImportProfileVersion newVersion, long expectedProfileRevision,
        CancellationToken cancellationToken);
}

public interface IImportProvenanceRepository
{
    Task<WriteOutcome> AddBatchAsync(ImportBatch batch, IReadOnlyList<ImportedRow> rows,
        CancellationToken cancellationToken);
    Task<WriteOutcome> AppendDecisionAsync(ImportDecision decision,
        CancellationToken cancellationToken);
    Task<WriteOutcome> LinkAcceptedAsync(ImportSourceLink link,
        CancellationToken cancellationToken);
    Task<ImportBatch?> GetBatchAsync(ImportBatchId id, CancellationToken cancellationToken);
}
```

- **Associations (LIA-004, EVT-007):** rows identify the event's liability or escrow account, cash component and linked transaction, and carry **no monetary balance**. `ReplaceForEventAsync` runs only inside the scope that updates the event with its expected revision, so association changes cannot commit against a stale event. Cross-row validation (same event, account type, matching amounts and directions, no duplicated economic effect) is performed in Domain/Application before the call.
- **Reconciliation state (REC-002, REC-003, REC-005):** `Valid`/`NeedsReverification` is mutable and revision-checked. Completed snapshots, their predecessor dependency rows and their association to the session are immutable and only appended. `GetAccountDependencyEdgesAsync` supplies explicit edges; downstream traversal is a Domain function under DESIGN-006, not a recursive SQL contract.
- **Import provenance (IMP-002, IMP-003, IMP-007, IMP-008):** profile versions are immutable. `AddAsync` writes the profile and version 1 in one scope; `AppendVersionAsync` inserts the new version and advances `current_version` under the expected profile revision. A batch references its exact profile version, or stores an immutable mapping snapshot when no saved profile is used; no workflow falls back to the current profile. Decisions are append-only; `decision_version` is assigned as the next value per row, and the unique constraint turns a concurrent duplicate into `ConcurrencyConflict`.

## 5. Unit of Work lifecycle and transaction ownership

1. Application use case receives a request and validates local input.
2. If user acknowledgment is needed, **evaluate impact first without holding a write transaction open**. Record the impact set identity: affected IDs, expected revisions and dependency edges used.
3. After acknowledgment, begin one Unit of Work; reload current records and revisions.
4. Recheck business invariants and acknowledgment validity against fresh state. If the reloaded impact set differs from the acknowledged one, stop with `AcknowledgmentRequired` and write nothing.
5. Check expected revisions immediately before each protected write, then persist all related aggregate mutations and immutable audit evidence through scope-bound repositories.
6. Commit once. Only after confirmed commit return success. If commit acknowledgment is lost, follow the uncertain-commit rules below.
7. On validation failure, concurrency conflict, exception or precommit cancellation: roll back/dispose without partial financial changes.

**Manual transfer:** create FinancialEvent plus both account movements and their components in one transaction. **Credit card payment:** checking decrease and liability decrease, each with correct transfer-component direction, in one transaction. **Investment purchase/sale:** event, cash movement(s), activity and audit commit together. **Reconciliation completion:** session status, membership, clearance and immutable completed snapshot commit together. **Liability or escrow payment:** the FinancialEvent, cash and linked liability/escrow transactions with their components, association rows and audit commit together. **Correction of a reconciled member (REC-006):** impact preview and acknowledgment occur before the scope; final execution reloads the transaction, its revision, affected completed snapshots and account dependency edges, then commits the correction, audit, verification-state changes and any session status change together. **Imported batch (IMP-007):** each accepted FinancialEvent is its own scope containing its transactions, components, audit and source links; unaccepted rows remain pending in the batch; a reimported row matching a corrected record is surfaced as a duplicate candidate, never overwritten or duplicated.

Do not open nested independent transactions for audit or child repositories. Savepoints are not part of the initial contract unless justified by a later approved use case. Avoid database transactions spanning dialogs, long CSV parsing, external I/O or user review.

**Operation identity and uncertain commit (AMD-P1-BLOCKERS-001 Section 10):** each financially significant write request carries a stable operation ID, persisted with its audit, batch or decision provenance, so the outcome can be determined by read-back. After `CommitOutcomeUnknown`, the application reads back by operation ID and expected record IDs/revisions before any retry; a retry reuses the same operation ID and must be idempotent. Success is reported only after confirmed commit or confirmed read-back. The physical location of the operation ID is a DESIGN-003 dependency (Section 9).

## 6. Concurrency, corrections and audit

- A mutable root starts with a positive revision. Update/void/restore uses `WHERE id = @id AND revision = @expectedRevision` and increments revision in the same write.
- If no row is affected, distinguish missing from stale when necessary; never overwrite. Concurrent child changes are protected by their owning aggregate root revision.
- Correction creates a complete immutable before/after snapshot (including component state), timestamp, reason when applicable, and relevant event ID; revision numbering is sequential.
- Snapshot insertion and financial mutation share the Unit of Work. Audit insertion failure aborts the mutation.
- Reconciled correction requires impact evaluation, user acknowledgment and fresh revalidation before write (REC-006). DESIGN-006 owns the invalidation algorithm; DESIGN-004 requires its inputs (affected revisions and account dependency edges) to be reloaded inside the final scope.
- Voided transactions remain retrievable for history but are excluded from active financial calculations. Restore is a new validated audited transition.
- Import provenance remains immutable independently of user-editable transaction fields. A changed display reference never destroys original imported reference. Completed reconciliation snapshots, dependency edges, import decisions and profile versions are append-only: repository contracts expose no update or delete, and DESIGN-003 triggers reject them (REC-005, IMP-008). Current verification state is the only mutable reconciliation state and is revision-checked (REC-003). Reimport never silently overwrites corrected records or creates a second movement (IMP-007).

## 7. Data mapping and query policies

- **GUID:** type-specific IDs reconstructed only from valid nonempty canonical GUIDs. Reject invalid persisted IDs; never silently replace with new IDs.
- **Money/AccountBalance:** convert decimal magnitude or signed position to exact INTEGER cents; reject fractional cents, currency mismatch and overflow. Never use REAL. Security face denomination (`face_value_cents`) follows the same rule and is required only for `PercentOfFaceValue` (PREC-010).
- **Investment decimals:** quantity and unit price are canonical decimal TEXT (ASCII base-10, no exponent, grouping or leading plus, no redundant zeros; zero is `0`) with at most 8 fractional digits (PREC-001–003). Mapping parses strictly and rejects noncanonical or over-scale values; persistence never rounds or converts to REAL (PREC-004–006).
- **DateOnly:** ISO date text; UTC timestamps use documented invariant encoding. Parse strictly and reject malformed values.
- **Enums:** explicit mapping of approved stable values; unknown persisted values fail visibly rather than defaulting.
- **Import profile configuration:** `mapping_json`, `parser_json` and `value_maps_json` are stored as canonical JSON text validated against `configuration_schema_version`. Unknown schema versions fail visibly; an existing batch is never interpreted with a newer profile version.
- **Components:** load and save transaction plus all owned components consistently. Never expose a partially populated transaction as a valid aggregate.
- **As-of valuations:** choose latest eligible effective date not after report date, with deterministic tie-break; do not use future values.
- **Historical categories/budgets:** selected published budget version uses its frozen hierarchy, not current category parents.
- **Query filters:** parameterized; use bounded paging for large lists; do not construct arbitrary SQL from UI-supplied column names.
- **Privacy:** diagnostics exclude sensitive raw transaction details, imported rows and audit JSON unless expressly required and protected.

## 8. Outcome and failure contract

| Outcome | Meaning | Workflow response |
|---|---|---|
| Success | Commit confirmed | Return committed IDs/new revisions |
| NotFound | Required identity absent | User-correctable missing-record result |
| ValidationFailure | Invalid local or cross-aggregate state | No commit; report field/rule |
| BusinessConflict | Financial event or lifecycle incompatible | No commit; report relevant rule |
| ConcurrencyConflict | Expected revision stale | No commit; reload/review |
| AcknowledgmentRequired | Reconciled impact not yet approved | Stop before write; request explicit acknowledgment |
| Cancelled | Operation cancelled before commit | Roll back and report cancellation |
| InfrastructureFailure | Unexpected connection/SQL/commit failure | No false success; preserve diagnostic cause |
| CommitOutcomeUnknown | Connection fails during commit acknowledgment | Do not claim rollback or success; verify persisted state by stable operation/record IDs before retry |

**Important:** A failed connection during commit may leave outcome uncertain. Blind retry can duplicate financial events. Section 5 defines the required stable operation identity, idempotent retry and read-back verification (AMD-P1-BLOCKERS-001 Section 10); these must be implemented before mutation workflows.

## 9. Dependencies and explicit exclusions

| Other design | DESIGN-004 boundary |
|---|---|
| DESIGN-002 | Domain invariants, aggregate identities and authoritative values are binding |
| DESIGN-003 | Physical tables, exact mapping, FK/index/migration behavior. Its full reference DDL must be revised per AMD-P1-BLOCKERS-001 Section 10 (face denomination, association, verification state, dependency, import profile/provenance tables, operation-ID storage, immutability triggers) before affected repositories are implemented; schema changes require amendment |
| DESIGN-005 | Financial event association and cross-aggregate validation algorithms (EVT-001–008, LIA-001–007, precision validation) |
| DESIGN-006 | Statement matching, completed membership and downstream reconciliation invalidation (REC-001–008, RIF-001–006) |
| DESIGN-007 | Import candidate matching, provenance interpretation and duplicate review (IMP-001–008) |

**Excluded:** repository implementations, SQL query bodies, migration execution, database connection factory code, DI registration, WPF ViewModels, CSV parsing, statement matching algorithms, downstream dependency traversal, import profile interpretation, generic repository framework, ORM, independent cache and financial calculations in infrastructure.

## 10. Verification and acceptance tests

### Contract tests

- Repository returns complete aggregates with stable IDs and owned children.
- Add/get/update preserves exact money, dates, reference numbers, enum values and optional fields.
- Missing record is distinct from stale revision; stale write changes nothing.
- Voided records remain available to audit/history but are absent from active totals.
- Original import reference `001025` survives later edited reference `1025`.
- Read models are immutable and page deterministically.
- Association rows round-trip and are rejected by the Domain/Application validator when the event or account membership is wrong; no association table stores a balance.
- Import profile versions are immutable; a batch reads back its exact version or mapping snapshot, and an existing batch never resolves to a newer profile version.
- Stale expected verification revision changes nothing; completed snapshots and dependency edges are unchanged after reverification appends a new snapshot.

### SQLite integration tests

- All repositories in one scope use the same transaction; independent scope cannot accidentally participate.
- Failed second transfer movement rolls back first movement and event.
- Failed audit insert rolls back correction.
- Investment cash and activity commit or roll back together.
- Reconciliation completion and snapshot are atomic.
- A scope disposed without commit rolls back and releases resources.
- Double commit and write-after-dispose fail.
- Foreign keys, uniqueness, precision, canonical decimal parsing and revision conflicts are verified against real SQLite.
- Cancellation before commit causes no partial records; postcommit cancellation is not misreported as rollback.
- Simulated uncertain commit outcome does not trigger blind duplicate retry.
- Mortgage payment (event, cash, liability and escrow transactions, association rows, audit) commits or rolls back as one unit; a failed association insert leaves no event.
- Event update with a stale expected revision after acknowledgment rejects the whole scope; a changed impact set after acknowledgment requires renewed acknowledgment and writes nothing.
- Correction to a reconciled member updates verification state, audit and session status atomically; failure at any step leaves prior state unchanged.
- Duplicate `decision_version` for the same row reports `ConcurrencyConflict`; profile versions, decisions and completed snapshot dependency rows reject UPDATE/DELETE.
- Partial import acceptance commits each accepted event with its source links and leaves unaccepted rows pending; a failed event commit leaves earlier committed events intact and that event absent.
- Read-back by operation ID reports a committed outcome after an unknown commit, and a retry with the same operation ID creates no duplicate event.

### Architectural checks

- Domain has no SQLite or repository implementation references.
- Application interfaces do not expose `SqliteConnection`, `SqliteTransaction`, SQL or WPF types.
- Infrastructure uses parameterized ADO.NET and owns connection/transaction disposal.
- No generic repository, ORM or unapproved package is introduced. Association, reconciliation-verification and import-provenance ports are feature-scoped and introduce no base repository.
- Financial invariants are tested in domain/application tests, not assumed enforced by schema alone.

## 11. Implementation handoff and gate

**First persistence assignments (IMP-001 Phase 4):** AGENT-019 connection infrastructure; AGENT-020 migration mechanism; AGENT-021 approved schema; AGENT-022 Unit of Work; AGENT-023 account repository; AGENT-024 transaction/component repository; AGENT-025 event repository; AGENT-026 immutable audit persistence. Assignment numbers are provisional; each requires a bounded authorization, explicit prerequisites, tests, zero warnings/errors and review. Association, reconciliation-verification and import-provenance/profile repositories are assigned only after the revised DESIGN-003 DDL is verified against SQLite (AMD-P1-BLOCKERS-001 Section 10).

**Acceptance checklist:**

- [x] Focused repository catalog and responsibilities defined.
- [x] Application/Infrastructure boundary defined.
- [x] Explicit Unit of Work lifecycle and atomic examples defined.
- [x] Optimistic concurrency and immutable audit behavior defined.
- [x] Mapping, query and error contracts defined.
- [x] Contract/integration verification inventory defined.
- [ ] Final integrated DESIGN-004 acceptance recorded by project owner.
- [ ] DESIGN-003 precision and association dependencies resolved before affected coding.
- [ ] Detailed DESIGN-005/006/007 contracts reconciled before dependent workflows.
- [ ] AMD-P1-BLOCKERS-001 persistence contract integration (association, reconciliation state, import provenance, Unit of Work) verified against revised DESIGN-003 DDL and SQLite tests.

**Approval statement proposed:** I approve DESIGN-004 as the authoritative repository and Unit of Work contract baseline, subject to explicit resolution of listed dependencies before affected implementation. This approval does not authorize financial-domain coding or database implementation.

**Revision history:**
- v1.0, January 1, 2027, consolidated design draft.
- v1.1, January 1, 2027, incorporated AMD-P1-BLOCKERS-001 (Sections 1.1, 2, 3, 4.1, 4.3, 5, 6, 7, 8, 9, 10, 11): focused association, reconciliation verification state and import profile/provenance contracts; Unit of Work atomicity, expected-revision timing, REC-006 acknowledgment, IMP-007 per-event commit and uncertain-commit handling; integrated persistence boundaries. No approval recorded; final DESIGN-004 acceptance remains open.
