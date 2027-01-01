# Financial Tracker 1.0
# DESIGN-004: Repository Contracts and Unit of Work

| Field | Value |
|---|---|
| Document ID | DESIGN-004 |
| Version | 1.0 consolidated design draft |
| Status | Approved |
| Date | January 1, 2027 |
| Governing documents | Conceptual Design; HLD-001 v2.1; DESIGN-002; DESIGN-003; IMP-001; SES-001 |
| Implementation authorized | **No** |

## 1. Purpose and authority

Define the **Application-facing persistence contracts** and transaction ownership for Financial Tracker 1.0. This document specifies responsibilities, interfaces in conceptual C# form, persistence boundaries, concurrency, failure semantics and verification. It does **not** implement repositories, SQL, migrations or financial workflows.

The approved baseline is C#/.NET 10, WPF, SQLite, direct ADO.NET (`Microsoft.Data.Sqlite`), focused repositories, explicit Unit of Work, and constructor injection. The Domain project has no persistence dependency. The Application project may depend on Domain; Infrastructure implements Application-defined ports and may depend on Application and Domain. WPF assembles dependencies at the composition root.

**Precedence:** approved domain and HLD contracts control. DESIGN-003 is a proposed physical schema; its unresolved precision and association decisions must not be silently decided by a repository implementation. DESIGN-005, DESIGN-006 and DESIGN-007 own their respective business algorithms.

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
| `IReconciliationRepository` | Session, membership and immutable verification revisions | Get complete session, create, update, append completion evidence |
| `ITransactionRevisionRepository` | Immutable transaction audit snapshots | Append, history; **no update/delete** |
| `IImportProvenanceRepository` | Original import batches/rows and transaction links | Add batch/rows, link accepted records, retrieve original values |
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
    Task CommitAsync(CancellationToken cancellationToken);
}
```

The properties above illustrate the **first core-workflow subset**; they do not require a giant interface containing every future repository. Prefer a narrowly composed scope or feature-specific factory when the all-repository surface becomes unwieldy. **One scope = one transaction owner.** A disposed uncommitted scope rolls back. Commit is permitted once; later writes/commits fail explicitly. Disposal releases transaction and connection even after errors.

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

## 5. Unit of Work lifecycle and transaction ownership

1. Application use case receives a request and validates local input.
2. If user acknowledgment is needed, **evaluate impact first without holding a write transaction open**.
3. After acknowledgment, begin one Unit of Work; reload current records and revisions.
4. Recheck business invariants and acknowledgment validity against fresh state.
5. Persist all related aggregate mutations and immutable audit evidence through scope-bound repositories.
6. Commit once. Only after confirmed commit return success.
7. On validation failure, concurrency conflict, exception or precommit cancellation: roll back/dispose without partial financial changes.

**Manual transfer:** create FinancialEvent plus both account movements and their components in one transaction. **Credit card payment:** checking decrease and liability decrease, each with correct transfer-component direction, in one transaction. **Investment purchase/sale:** event, cash movement(s), activity and audit commit together. **Reconciliation completion:** session status, membership, clearance and immutable completed snapshot commit together. **Imported batch:** selectively accepted events may commit independently, but each event is atomic; source links are committed with their accepted records.

Do not open nested independent transactions for audit or child repositories. Savepoints are not part of the initial contract unless justified by a later approved use case. Avoid database transactions spanning dialogs, long CSV parsing, external I/O or user review.

## 6. Concurrency, corrections and audit

- A mutable root starts with a positive revision. Update/void/restore uses `WHERE id = @id AND revision = @expectedRevision` and increments revision in the same write.
- If no row is affected, distinguish missing from stale when necessary; never overwrite. Concurrent child changes are protected by their owning aggregate root revision.
- Correction creates a complete immutable before/after snapshot (including component state), timestamp, reason when applicable, and relevant event ID; revision numbering is sequential.
- Snapshot insertion and financial mutation share the Unit of Work. Audit insertion failure aborts the mutation.
- Reconciled correction requires impact evaluation, user acknowledgment and fresh revalidation before write; DESIGN-006 owns downstream invalidation details.
- Voided transactions remain retrievable for history but are excluded from active financial calculations. Restore is a new validated audited transition.
- Import provenance remains immutable independently of user-editable transaction fields. A changed display reference never destroys original imported reference.

## 7. Data mapping and query policies

- **GUID:** type-specific IDs reconstructed only from valid nonempty canonical GUIDs. Reject invalid persisted IDs; never silently replace with new IDs.
- **Money/AccountBalance:** convert decimal magnitude or signed position to exact INTEGER cents; reject fractional cents, currency mismatch and overflow. Never use REAL.
- **Investment decimals:** store canonical decimal TEXT; no authoritative SQLite REAL conversion. Quantity/price scale and rounding await approved investment value-object contracts.
- **DateOnly:** ISO date text; UTC timestamps use documented invariant encoding. Parse strictly and reject malformed values.
- **Enums:** explicit mapping of approved stable values; unknown persisted values fail visibly rather than defaulting.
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

**Important:** A failed connection during commit may leave outcome uncertain. Blind retry can duplicate financial events. Stable IDs, idempotent workflow handling and read-back verification must address this before mutation workflows are implemented.

## 9. Dependencies and explicit exclusions

| Other design | DESIGN-004 boundary |
|---|---|
| DESIGN-002 | Domain invariants, aggregate identities and authoritative values are binding |
| DESIGN-003 | Physical tables, exact mapping, FK/index/migration behavior; schema changes require amendment |
| DESIGN-005 | Financial event association and cross-aggregate validation algorithms |
| DESIGN-006 | Statement matching, completed membership and downstream reconciliation invalidation |
| DESIGN-007 | Import candidate matching, provenance interpretation and duplicate review |

**Excluded:** repository implementations, SQL query bodies, migration execution, database connection factory code, DI registration, WPF ViewModels, CSV parsing, statement matching algorithms, generic repository framework, ORM, independent cache and financial calculations in infrastructure.

## 10. Verification and acceptance tests

### Contract tests

- Repository returns complete aggregates with stable IDs and owned children.
- Add/get/update preserves exact money, dates, reference numbers, enum values and optional fields.
- Missing record is distinct from stale revision; stale write changes nothing.
- Voided records remain available to audit/history but are absent from active totals.
- Original import reference `001025` survives later edited reference `1025`.
- Read models are immutable and page deterministically.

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

### Architectural checks

- Domain has no SQLite or repository implementation references.
- Application interfaces do not expose `SqliteConnection`, `SqliteTransaction`, SQL or WPF types.
- Infrastructure uses parameterized ADO.NET and owns connection/transaction disposal.
- No generic repository, ORM or unapproved package is introduced.
- Financial invariants are tested in domain/application tests, not assumed enforced by schema alone.

## 11. Implementation handoff and gate

**First persistence assignments (IMP-001 Phase 4):** AGENT-019 connection infrastructure; AGENT-020 migration mechanism; AGENT-021 approved schema; AGENT-022 Unit of Work; AGENT-023 account repository; AGENT-024 transaction/component repository; AGENT-025 event repository; AGENT-026 immutable audit persistence. Assignment numbers are provisional; each requires a bounded authorization, explicit prerequisites, tests, zero warnings/errors and review.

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

**Approval statement proposed:** I approve DESIGN-004 as the authoritative repository and Unit of Work contract baseline, subject to explicit resolution of listed dependencies before affected implementation. This approval does not authorize financial-domain coding or database implementation.

**Revision history:** v1.0, January 1, 2027, consolidated design draft.
