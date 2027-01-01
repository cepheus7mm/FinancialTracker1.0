# Financial Tracker 1.0 — DESIGN-003: SQLite Database Schema

| Field | Value |
|---|---|
| Document ID | DESIGN-003 |
| Version | 1.0 consolidated design |
| Status | Complete design draft; scope approved; final integrated design acceptance approved |
| Date | January 1, 2027 |
| Authority | Project Owner |
| Governing documents | Conceptual Design; HLD-001 v2.1; DESIGN-002; IMP-001; SES-001 |
| Implementation authorized | **No** |

## 1. Purpose, precedence and decisions

This document specifies the **initial-release logical and physical SQLite schema** for Financial Tracker 1.0. The project owner approved the DESIGN-003 scope and delegated completion as one integrated design. Approval of scope is not approval of every newly proposed storage choice, and is not authorization to execute migrations or implement repositories. If this specification conflicts with an approved domain contract, the domain contract controls and the discrepancy must be resolved by change control.

**Baseline:** one normalized SQLite database; direct ADO.NET through `Microsoft.Data.Sqlite`; stable GUID identities; foreign keys enabled on every connection; `STRICT` tables where practical; integer cents for money; canonical decimal text for quantities/prices; optimistic concurrency; immutable JSON audit snapshots; versioned migrations; atomic related writes. No ORM, general ledger, or independently authoritative derived totals.

**Design resolutions proposed for integrated acceptance:**

- DB-001: GUIDs stored as canonical lowercase 36-character TEXT, checked for length and basic shape; application validates actual GUID format and nonempty value. No conversion to rowid identity.
- DB-002: Monetary amounts stored in signed INTEGER cents; nonnegative `Money` columns have `CHECK(amount >= 0)`. Signed `AccountBalance` columns permit the full signed 64-bit range. Conversion rejects fractional cents and overflow.
- DB-003: Quantities and unit prices stored as canonical base-10 TEXT with no exponent, no leading plus, no redundant leading/trailing zeros, and a single zero representation. The domain defines precision/rounding before writing; SQLite does not do decimal arithmetic.
- DB-004: DateOnly uses ISO `YYYY-MM-DD` TEXT; UTC instants use `YYYY-MM-DDTHH:MM:SS.fffffffZ` TEXT. Domain/application validates real calendar dates.
- DB-005: Enums stored as stable named TEXT values with `CHECK` lists; changing a persisted enum requires a migration.
- DB-006: Foreign keys default to `RESTRICT`/`NO ACTION`; owned child deletion is controlled by aggregate operations, not cascading financial-history erasure.
- DB-007: Mutable roots use positive INTEGER `revision`; updates compare expected revision and increment in the same statement; zero updated rows means conflict or missing row.
- DB-008: Transaction revision rows contain immutable, versioned before/after JSON snapshots and metadata; application writes them in the same transaction as the mutation.
- DB-009: Explicit unique constraints enforce structural identities; indexes support account/date, event membership, category, historical valuation, and reconciliation lookups.
- DB-010: Multi-record financial operations share one explicit database transaction; a failed invariant or audit write rolls back the whole operation.
- DB-011: Ownership, institution and category relationships are effective-dated; published budgets bind to an immutable hierarchy snapshot.
- DB-012: Ordered migrations use a migration ledger, validation and backup/recovery policy; migrations are tested on empty and populated databases.
- DB-013: SQL enforces local row constraints and referential integrity; domain/application enforce cross-row sums, temporal overlap, category cycles, event balance, and financial correctness.

**HLD reconciliation:** HLD v2.1 adds `OpeningPosition` to InvestmentActivityKind and specifies 70%–200% list zoom (the latter is UI-only). DESIGN-002 earlier listed six investment activity kinds; this schema includes `OpeningPosition` as the later approved HLD amendment. The HLD's earlier uncertainty about a FinancialEvents table is resolved by DESIGN-002's persisted FinancialEvent contract.

## 2. Storage and integrity conventions

- Every root uses an immutable TEXT GUID primary key and a positive revision where mutable. Child identities are used where independent reference/audit is required; relationship tables use composite keys.
- Foreign keys must be enabled and checked (`PRAGMA foreign_keys=ON`; `PRAGMA foreign_key_check`). `CHECK` is not a substitute for domain validation.
- Money is never REAL; SQL `SUM()` over INTEGER cents may overflow and must be handled explicitly. Domain decimal arithmetic checks bounds before storage.
- Canonical decimal TEXT is parsed and calculated using .NET decimal (or a separately approved exact arithmetic contract). SQLite `CAST(... AS REAL)` is prohibited for authoritative values. Exact quantity and price scale limits, Treasury percent-of-face convention and rounding require approval before investment implementation.
- Audit snapshots preserve original field values and associated child state. Snapshot schema version is mandatory. Application writes must prohibit UPDATE/DELETE of immutable history; optional database triggers reinforce this.
- Historical reports use transaction date, as-of valuation effective date, opening-position rules, effective-dated ownership/institution/category relationships, and explicit completeness indicators computed at query/report time.
- No persisted authoritative account current balance, holding current quantity, investment total, parent budget total, budget actual, or net worth.

## 3. Entity inventory and relationships

| Family | Tables | Ownership and meaning |
|---|---|---|
| Foundation | owners, institutions, accounts, account_owners, account_institutions | Account identity independent of institution; effective-dated joint ownership |
| Events | financial_events, account_transactions, financial_components | Transaction belongs to account/event; components owned by transaction |
| Categories/budgets | categories, category_parent_history, budgets, budget_hierarchy, budget_allocations, budget_month_allocations | Immutable published version and historical hierarchy |
| Investments | securities, investment_holdings, investment_activities, security_valuations, holding_bucket_history, account_bucket_history | Quantity derived from activity; prices from valuation |
| Physical | physical_assets, physical_asset_owners, physical_asset_valuations, metal_positions, metal_unit_prices | Physical asset value and optional metal quantity × price |
| Reconciliation | reconciliation_sessions, reconciliation_entries, reconciliation_members, reconciliation_revisions | Statement membership and immutable completed evidence |
| Audit | transaction_revisions | Complete before/after immutable snapshots |
| Imports | import_batches, imported_rows, import_transaction_links | Source provenance separate from editable transaction fields |
| Operations | schema_migrations | Ordered migration ledger |

## 4. Proposed baseline SQL DDL

The following is an **integrated reference DDL**, intended for review and later migration decomposition. It is not a production migration script. SQLite-specific integrity limits and cross-aggregate checks are described after the DDL.


```sql
PRAGMA foreign_keys = ON;
CREATE TABLE owners (id TEXT PRIMARY KEY, name TEXT NOT NULL CHECK(length(trim(name))>0), status TEXT NOT NULL DEFAULT 'Active' CHECK(status IN ('Active','Inactive')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE institutions (id TEXT PRIMARY KEY, name TEXT NOT NULL CHECK(length(trim(name))>0), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE accounts (id TEXT PRIMARY KEY, name TEXT NOT NULL CHECK(length(trim(name))>0), account_type TEXT NOT NULL CHECK(account_type IN ('Checking','Savings','MoneyMarket','Brokerage','Retirement401k','IRA','CreditCard','Mortgage','Loan','OtherAsset','OtherLiability')), balance_type TEXT NOT NULL CHECK(balance_type IN ('Asset','Liability')), currency TEXT NOT NULL DEFAULT 'USD' CHECK(currency='USD'), opening_balance_cents INTEGER NOT NULL, opening_date TEXT NOT NULL, lifecycle TEXT NOT NULL CHECK(lifecycle IN ('Active','Inactive','Closed')), description TEXT, revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE account_owners (account_id TEXT NOT NULL REFERENCES accounts(id), owner_id TEXT NOT NULL REFERENCES owners(id), effective_from TEXT NOT NULL, effective_through TEXT, PRIMARY KEY(account_id,owner_id,effective_from), CHECK(effective_through IS NULL OR effective_through>=effective_from)) STRICT;
CREATE TABLE account_institutions (account_id TEXT NOT NULL REFERENCES accounts(id), institution_id TEXT NOT NULL REFERENCES institutions(id), effective_from TEXT NOT NULL, effective_through TEXT, PRIMARY KEY(account_id,effective_from), CHECK(effective_through IS NULL OR effective_through>=effective_from)) STRICT;
CREATE TABLE financial_events (id TEXT PRIMARY KEY, kind TEXT NOT NULL CHECK(kind IN ('Ordinary','Transfer','Investment','LiabilityPayment','Adjustment')), status TEXT NOT NULL CHECK(status IN ('Active','Pending','Voided')), description TEXT, revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE categories (id TEXT PRIMARY KEY, name TEXT NOT NULL CHECK(length(trim(name))>0), category_type TEXT NOT NULL CHECK(category_type IN ('Income','Expense','NonBudget')), status TEXT NOT NULL CHECK(status IN ('Active','Inactive')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE category_parent_history (category_id TEXT NOT NULL REFERENCES categories(id), effective_from TEXT NOT NULL, parent_category_id TEXT REFERENCES categories(id), effective_through TEXT, PRIMARY KEY(category_id,effective_from), CHECK(parent_category_id IS NULL OR parent_category_id<>category_id), CHECK(effective_through IS NULL OR effective_through>=effective_from)) STRICT;
CREATE TABLE account_transactions (id TEXT PRIMARY KEY, account_id TEXT NOT NULL REFERENCES accounts(id), event_id TEXT NOT NULL REFERENCES financial_events(id), transaction_date TEXT NOT NULL, posting_date TEXT, amount_cents INTEGER NOT NULL CHECK(amount_cents>=0), movement_direction TEXT NOT NULL CHECK(movement_direction IN ('Increase','Decrease')), transaction_kind TEXT NOT NULL CHECK(transaction_kind IN ('Income','Expense','Transfer','InvestmentPurchase','InvestmentSale','InvestmentIncome','Adjustment','Composite')), description TEXT, reference_number TEXT, lifecycle TEXT NOT NULL CHECK(lifecycle IN ('Active','Voided')), clearance_status TEXT NOT NULL DEFAULT 'Uncleared' CHECK(clearance_status IN ('Uncleared','Cleared','Reconciled')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE financial_components (id TEXT PRIMARY KEY, transaction_id TEXT NOT NULL REFERENCES account_transactions(id), amount_cents INTEGER NOT NULL CHECK(amount_cents>=0), kind TEXT NOT NULL CHECK(kind IN ('Income','Expense','Transfer','LiabilityPrincipal','Escrow','InvestmentPrincipal')), direction TEXT NOT NULL CHECK(direction IN ('Increase','Decrease')), category_id TEXT REFERENCES categories(id), description TEXT) STRICT;
CREATE TABLE budgets (id TEXT PRIMARY KEY, budget_year INTEGER NOT NULL CHECK(budget_year BETWEEN 1900 AND 9999), version INTEGER NOT NULL CHECK(version>0), effective_date TEXT NOT NULL, status TEXT NOT NULL CHECK(status IN ('Draft','Active','Superseded')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0), UNIQUE(budget_year,version)) STRICT;
CREATE TABLE budget_hierarchy (budget_id TEXT NOT NULL REFERENCES budgets(id), category_id TEXT NOT NULL REFERENCES categories(id), parent_category_id TEXT REFERENCES categories(id), category_name TEXT NOT NULL, category_type TEXT NOT NULL CHECK(category_type IN ('Income','Expense','NonBudget')), PRIMARY KEY(budget_id,category_id), FOREIGN KEY(budget_id,parent_category_id) REFERENCES budget_hierarchy(budget_id,category_id), CHECK(parent_category_id IS NULL OR parent_category_id<>category_id)) STRICT;
CREATE TABLE budget_allocations (budget_id TEXT NOT NULL, category_id TEXT NOT NULL, annual_cents INTEGER NOT NULL CHECK(annual_cents>=0), PRIMARY KEY(budget_id,category_id), FOREIGN KEY(budget_id,category_id) REFERENCES budget_hierarchy(budget_id,category_id)) STRICT;
CREATE TABLE budget_month_allocations (budget_id TEXT NOT NULL, category_id TEXT NOT NULL, month INTEGER NOT NULL CHECK(month BETWEEN 1 AND 12), amount_cents INTEGER NOT NULL CHECK(amount_cents>=0), PRIMARY KEY(budget_id,category_id,month), FOREIGN KEY(budget_id,category_id) REFERENCES budget_allocations(budget_id,category_id)) STRICT;
CREATE TABLE securities (id TEXT PRIMARY KEY, name TEXT NOT NULL CHECK(length(trim(name))>0), symbol TEXT, security_type TEXT NOT NULL CHECK(security_type IN ('Stock','ETF','MutualFund','Bond','Treasury','MoneyMarketFund','Other')), price_convention TEXT NOT NULL CHECK(price_convention IN ('PerUnit','PercentOfFaceValue')), currency TEXT NOT NULL DEFAULT 'USD' CHECK(currency='USD'), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE investment_holdings (id TEXT PRIMARY KEY, account_id TEXT NOT NULL REFERENCES accounts(id), security_id TEXT NOT NULL REFERENCES securities(id), status TEXT NOT NULL CHECK(status IN ('Active','Closed')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0), UNIQUE(account_id,security_id)) STRICT;
CREATE TABLE investment_activities (id TEXT PRIMARY KEY, holding_id TEXT NOT NULL REFERENCES investment_holdings(id), event_id TEXT NOT NULL REFERENCES financial_events(id), activity_date TEXT NOT NULL, activity_kind TEXT NOT NULL CHECK(activity_kind IN ('OpeningPosition','Purchase','Sale','Reinvestment','TransferIn','TransferOut','QuantityAdjustment')), quantity_text TEXT NOT NULL CHECK(length(quantity_text)>0), quantity_direction TEXT NOT NULL CHECK(quantity_direction IN ('Increase','Decrease')), lifecycle TEXT NOT NULL DEFAULT 'Active' CHECK(lifecycle IN ('Active','Voided')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE security_valuations (id TEXT PRIMARY KEY, security_id TEXT NOT NULL REFERENCES securities(id), effective_date TEXT NOT NULL, unit_price_text TEXT NOT NULL CHECK(length(unit_price_text)>0), source TEXT NOT NULL CHECK(length(trim(source))>0), recorded_at TEXT NOT NULL) STRICT;
CREATE TABLE holding_bucket_history (holding_id TEXT NOT NULL REFERENCES investment_holdings(id), effective_from TEXT NOT NULL, effective_through TEXT, bucket TEXT NOT NULL CHECK(bucket IN ('Bucket1','Bucket2','Bucket3','Unallocated','Excluded')), PRIMARY KEY(holding_id,effective_from), CHECK(effective_through IS NULL OR effective_through>=effective_from)) STRICT;
CREATE TABLE account_bucket_history (account_id TEXT NOT NULL REFERENCES accounts(id), effective_from TEXT NOT NULL, effective_through TEXT, bucket TEXT NOT NULL CHECK(bucket IN ('Bucket1','Bucket2','Bucket3','Unallocated','Excluded')), PRIMARY KEY(account_id,effective_from), CHECK(effective_through IS NULL OR effective_through>=effective_from)) STRICT;
CREATE TABLE physical_assets (id TEXT PRIMARY KEY, name TEXT NOT NULL CHECK(length(trim(name))>0), asset_type TEXT NOT NULL CHECK(asset_type IN ('RealEstate','PreciousMetal','Other')), status TEXT NOT NULL CHECK(status IN ('Active','Inactive','Disposed')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE physical_asset_owners (asset_id TEXT NOT NULL REFERENCES physical_assets(id), owner_id TEXT NOT NULL REFERENCES owners(id), effective_from TEXT NOT NULL, effective_through TEXT, PRIMARY KEY(asset_id,owner_id,effective_from), CHECK(effective_through IS NULL OR effective_through>=effective_from)) STRICT;
CREATE TABLE physical_asset_valuations (id TEXT PRIMARY KEY, asset_id TEXT NOT NULL REFERENCES physical_assets(id), effective_date TEXT NOT NULL, value_cents INTEGER NOT NULL CHECK(value_cents>=0), source TEXT NOT NULL, recorded_at TEXT NOT NULL) STRICT;
CREATE TABLE metal_positions (asset_id TEXT NOT NULL REFERENCES physical_assets(id), effective_date TEXT NOT NULL, quantity_text TEXT NOT NULL, PRIMARY KEY(asset_id,effective_date)) STRICT;
CREATE TABLE metal_unit_prices (id TEXT PRIMARY KEY, asset_id TEXT NOT NULL REFERENCES physical_assets(id), effective_date TEXT NOT NULL, unit_price_text TEXT NOT NULL, source TEXT NOT NULL, recorded_at TEXT NOT NULL) STRICT;
CREATE TABLE reconciliation_sessions (id TEXT PRIMARY KEY, account_id TEXT NOT NULL REFERENCES accounts(id), statement_start_date TEXT NOT NULL, statement_end_date TEXT NOT NULL, statement_ending_balance_cents INTEGER NOT NULL, status TEXT NOT NULL CHECK(status IN ('InProgress','Completed','Reopened','Abandoned')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0), CHECK(statement_end_date>=statement_start_date), UNIQUE(id,account_id)) STRICT;
CREATE TABLE reconciliation_entries (id TEXT PRIMARY KEY, session_id TEXT NOT NULL REFERENCES reconciliation_sessions(id), statement_reference TEXT, statement_date TEXT, statement_amount_cents INTEGER, description TEXT) STRICT;
CREATE TABLE reconciliation_members (session_id TEXT NOT NULL REFERENCES reconciliation_sessions(id), transaction_id TEXT NOT NULL REFERENCES account_transactions(id), entry_id TEXT REFERENCES reconciliation_entries(id), PRIMARY KEY(session_id,transaction_id)) STRICT;
CREATE TABLE reconciliation_revisions (id TEXT PRIMARY KEY, session_id TEXT NOT NULL REFERENCES reconciliation_sessions(id), revision_number INTEGER NOT NULL CHECK(revision_number>0), snapshot_version INTEGER NOT NULL CHECK(snapshot_version>0), completed_at TEXT NOT NULL, snapshot_json TEXT NOT NULL CHECK(json_valid(snapshot_json)), UNIQUE(session_id,revision_number)) STRICT;
CREATE TABLE transaction_revisions (id TEXT PRIMARY KEY, transaction_id TEXT NOT NULL REFERENCES account_transactions(id), revision_number INTEGER NOT NULL CHECK(revision_number>0), changed_at TEXT NOT NULL, reason TEXT, event_id TEXT REFERENCES financial_events(id), snapshot_version INTEGER NOT NULL CHECK(snapshot_version>0), before_json TEXT NOT NULL CHECK(json_valid(before_json)), after_json TEXT NOT NULL CHECK(json_valid(after_json)), UNIQUE(transaction_id,revision_number)) STRICT;
CREATE TABLE import_batches (id TEXT PRIMARY KEY, source_name TEXT NOT NULL, imported_at TEXT NOT NULL, status TEXT NOT NULL CHECK(status IN ('Review','PartiallyCommitted','Committed','Cancelled')), revision INTEGER NOT NULL DEFAULT 1 CHECK(revision>0)) STRICT;
CREATE TABLE imported_rows (id TEXT PRIMARY KEY, batch_id TEXT NOT NULL REFERENCES import_batches(id), source_row_number INTEGER NOT NULL CHECK(source_row_number>0), raw_record TEXT NOT NULL, original_reference_number TEXT, original_transaction_date TEXT, original_posting_date TEXT, original_amount_text TEXT, source_transaction_id TEXT, disposition TEXT NOT NULL CHECK(disposition IN ('Pending','Accepted','Skipped','Rejected')), UNIQUE(batch_id,source_row_number)) STRICT;
CREATE TABLE import_transaction_links (imported_row_id TEXT NOT NULL REFERENCES imported_rows(id), transaction_id TEXT NOT NULL REFERENCES account_transactions(id), PRIMARY KEY(imported_row_id,transaction_id)) STRICT;
CREATE TABLE schema_migrations (version INTEGER PRIMARY KEY CHECK(version>0), name TEXT NOT NULL, checksum TEXT NOT NULL, applied_at TEXT NOT NULL) STRICT;
CREATE INDEX ix_account_owners_owner_dates ON account_owners(owner_id,effective_from,effective_through);
CREATE INDEX ix_account_institutions_institution ON account_institutions(institution_id,effective_from);
CREATE INDEX ix_transactions_account_date ON account_transactions(account_id,transaction_date,id);
CREATE INDEX ix_transactions_event ON account_transactions(event_id);
CREATE INDEX ix_transactions_reference ON account_transactions(account_id,reference_number);
CREATE INDEX ix_components_transaction ON financial_components(transaction_id);
CREATE INDEX ix_components_category ON financial_components(category_id,kind);
CREATE INDEX ix_category_parent_history_parent ON category_parent_history(parent_category_id,effective_from);
CREATE INDEX ix_budgets_year_status ON budgets(budget_year,status);
CREATE INDEX ix_holdings_security ON investment_holdings(security_id);
CREATE INDEX ix_activities_holding_date ON investment_activities(holding_id,activity_date);
CREATE INDEX ix_activities_event ON investment_activities(event_id);
CREATE INDEX ix_security_valuations_asof ON security_valuations(security_id,effective_date DESC,recorded_at DESC,id);
CREATE INDEX ix_physical_valuations_asof ON physical_asset_valuations(asset_id,effective_date DESC,recorded_at DESC,id);
CREATE INDEX ix_metal_prices_asof ON metal_unit_prices(asset_id,effective_date DESC,recorded_at DESC,id);
CREATE INDEX ix_reconciliation_account_period ON reconciliation_sessions(account_id,statement_end_date);
CREATE INDEX ix_reconciliation_members_transaction ON reconciliation_members(transaction_id);
CREATE INDEX ix_transaction_revisions_date ON transaction_revisions(transaction_id,changed_at);
CREATE INDEX ix_imported_rows_source_id ON imported_rows(source_transaction_id);
CREATE TRIGGER prevent_transaction_revision_update BEFORE UPDATE ON transaction_revisions BEGIN SELECT RAISE(ABORT,'transaction revisions are immutable'); END;
CREATE TRIGGER prevent_transaction_revision_delete BEFORE DELETE ON transaction_revisions BEGIN SELECT RAISE(ABORT,'transaction revisions are immutable'); END;
CREATE TRIGGER prevent_reconciliation_revision_update BEFORE UPDATE ON reconciliation_revisions BEGIN SELECT RAISE(ABORT,'reconciliation revisions are immutable'); END;
CREATE TRIGGER prevent_reconciliation_revision_delete BEFORE DELETE ON reconciliation_revisions BEGIN SELECT RAISE(ABORT,'reconciliation revisions are immutable'); END;
```


## 5. Domain-to-database enforcement matrix

| Invariant | Database enforcement | Domain/application enforcement |
|---|---|---|
| Transaction belongs to account and event | NOT NULL foreign keys | Valid event context |
| Transaction components | FK, nonnegative cents | At least one; exact sum and currency; compatible kinds/directions |
| Transfer and card payment | Event membership FK | Correct paired directions, both accounts, zero consolidated effect; pending import exception |
| Opening balances | Signed cents and opening date stored | Opening-day inclusion and historical recalculation |
| Budgets | Unique version; month 1–12; nonnegative allocations | Exactly 12 months, sum equals annual, only leaf allocations, published version immutable |
| Category hierarchy | Parent FK and no self-parent | No cycles, valid types, nonoverlapping effective periods, historical selection |
| Ownership/institution history | FKs and date-order checks | Nonoverlapping effective periods; owner coverage; household counted once |
| Investments | Activity/holding/event FKs | Nonnegative derived quantity, price precision, purchase/sale cash coordination, sweep nonoverlap |
| Valuation | Effective dates and sources stored | Latest effective <= as-of; tie-break resolution; staleness/completeness; no future valuation |
| Reconciliation | Session/member/revision FKs | Same-account membership, no duplicate completed membership, zero difference, reopening and downstream invalidation |
| Corrections | Revision uniqueness; immutable audit triggers | Expected revision, complete snapshots, acknowledgment, atomic commit |
| Imports | Source rows retained and linked | Duplicate review, legitimate checks preserved, provenance never overwritten |

**Important:** SQLite foreign keys alone cannot ensure a reconciliation member's transaction account matches its session account, that `entry_id` belongs to the same session, or that published budget allocations are immutable. These require validated application writes and integration tests; a future review may add composite FKs or targeted triggers. The schema does not claim these rules are already enforced by SQL.

## 6. Open precision and modeling dependencies (must resolve before affected coding)

1. **Quantity/price contract:** exact maximum digits, fractional scales, rounding and percent-of-face valuation formula remain dependent on investment value-object design (AGENT-011). Until approved, `quantity_text` and `unit_price_text` are storage placeholders, not a complete arithmetic contract.
2. **Valuation duplicates:** multiple valuations on the same effective date are allowed for correction/history. Select deterministically using effective date, recorded timestamp and ID, or add a separately approved supersession model; never arbitrarily select a row.
3. **Precious metals:** decide whether a metal asset uses directly entered total valuation or quantity × unit price for a given report; the two must never be added together. PhysicalAssetValuation remains an independent historical record.
4. **Cash representation:** account-balance bucket participation is allowed only for eligible, nonoverlapping cash; a sweep fund holding cannot simultaneously be counted as cash.
5. **Reconciliation:** DESIGN-006 owns detailed statement matching, downstream invalidation and completed-membership conflict handling. The current member schema needs validation for session/entry/account consistency before implementation.
6. **Import:** DESIGN-007 owns source mapping, candidate matching, disposition transitions and duplicate-review rules; this schema only preserves source facts and links.
7. **Event association:** DESIGN-005 may require explicit relationship records for escrow/liability and other cross-aggregate relationships. Add only after approving their exact semantics, without inserting RelatedAccountId into FinancialComponent.
8. **Category changes and published budget versions:** immutable `budget_hierarchy` snapshots are proposed. Enforce a complete, cycle-free snapshot and freeze it at publication. Published allocations must be immutable.
9. **Holding identity:** `UNIQUE(account_id,security_id)` assumes one persistent holding per account/security across closure and reopening; if separate lots/positions are required, amend explicitly. Tax lots remain deferred.
10. **Date and GUID validation:** basic SQLite TEXT checks do not prove a valid GUID or real calendar date. Mapping validation is mandatory; stronger SQL checks may be added at migration review.
11. **Account institution current association:** effective-dated history is authoritative; current institution is computed as-of rather than independently stored.
12. **Schema completeness:** additional association tables or constraints required by later approved DESIGN-005/006/007 contracts must be incorporated before Gate 1; do not silently invent them during coding.

## 7. Migration and recovery design

- Split the approved reference DDL into sequential migration units by dependencies: foundations, events/transactions, budgets/categories, investments/assets, reconciliation/audit, imports/indexes.
- A migration has a unique increasing version, descriptive name and content checksum. Validate ledger/checksums before applying; reject unknown or modified previously applied migrations.
- Take a verified, user-controlled backup before destructive or potentially incompatible upgrades. Run `PRAGMA integrity_check` and `foreign_key_check` before/after migrations; fail safely and retain the original database on migration failure.
- Execute schema changes and ledger insertion atomically where SQLite supports it; never assume every PRAGMA is transactional. Test SQLite rebuild-table migration patterns separately.
- A database newer than the application-supported schema must be rejected with a clear error, not silently downgraded.
- Restore and export are separate workflows; DESIGN-003 specifies schema support, not backup implementation.

## 8. Verification specification

**Schema tests against actual SQLite:** all DDL executes on supported SQLite; STRICT behavior; FK rejection; CHECK rejection; duplicate PK/unique rejection; audit UPDATE/DELETE rejection; index inventory; foreign-key and integrity checks.

**Mapping tests:** GUID and date round trips; cents at zero and signed 64-bit limits; fractional cents/overflow rejection; reference number `001025` preservation; canonical decimal text round trips; null optional fields.

**Atomicity tests:** transaction plus components plus audit rollback together; paired transfers/card payments commit together; purchase cash plus activity commit together; optimistic concurrency stale revision fails without partial write; reconciliation completion history is atomic.

**Historical tests:** category move and old budget hierarchy; account servicer change; joint ownership counted once; opening-day transaction; as-of valuations never use future values; corrected/voided records update derived reports while retaining audit; incomplete valuation reporting.

**Adversarial tests:** two same-day same-amount checks with distinct references both survive; imported pending transfer has no fabricated counterpart; invalid component sum rejected by domain even though SQL accepts rows; category cycle and overlapping owner periods rejected; a transaction cannot be silently counted in two completed reconciliations.

## 9. Acceptance and implementation gate

- [x] Scope approved by project owner.
- [x] Complete initial logical table inventory and reference SQL DDL drafted.
- [x] Keys, major relationships, checks, indexes and immutable audit triggers specified.
- [x] Migration/recovery and verification requirements documented.
- [x] Domain-vs-SQL enforcement boundaries documented.
- [ ] Final integrated design accepted by project owner.
- [ ] Precision and cross-design dependencies resolved before affected implementations.
- [ ] DESIGN-004 through DESIGN-007 integrated where they require schema changes.
- [ ] Production migrations and repository code authorized under separate AGENT assignments.

**Change control:** No coding agent may change an approved table contract, monetary representation, relationship or invariant without a documented design amendment and project-owner approval. This specification is design work only, not authorization to create the production database.

## 10. Traceability and handoff

- CD-002/009, FIN-001: owners, accounts, institution/ownership history and opening balances.
- CD-010/016, FIN-004/005, FRD-TXN-001–005: events, transactions, components, reference numbers, audit.
- CD-011/014/015, FIN-006: categories, historical hierarchy, annual budget versions and allocations.
- CD-006/013, FIN-002/003: securities, activities, valuations, assets and buckets.
- CD-012: reconciliation sessions, entries, membership and verification revisions.
- CD-004, FRD-IMP-001–006: import provenance and duplicate-review integration.
- CD-017/019: migrations, backup/restore integrity and local data security boundaries.
- DESIGN-002 CR-001–008: exact cents, event relationships, credit-card movement, investment nonoverlap, budget hierarchy snapshots, joint ownership, reconciliation separation and child identity policies.
- IMP-001 Phase 1 Gate 1: design completion; Phase 4 AGENT-019–026: subsequent separately authorized persistence implementation.

**Revision record:** v1.0, January 1, 2027: integrated scope, physical schema, constraints, indexing, migrations, verification and unresolved dependency register.
