# Financial Tracker 2.0: High-Level Design

**Document ID:** HLD-001  
**Version:** 0.5 working draft  
**Status:** Draft; approved decisions are identified individually  
**Companion requirements:** ConceptualDesign.md Version 1.0 approved, Version 1.1 proposed amendment FRD-REV-001  
**Engineering standards:** SES-001, approved

## 1. Purpose and scope

Describe how the Financial Tracker requirements will be implemented through independently testable modules, domain models, interfaces, persistence boundaries, and presentation workflows. This is a high-level design, not a detailed class specification.

## 2. Approved technical and architectural decisions

| ID | Decision | Status |
|---|---|---|
| HLD-TECH-001 | C# and .NET 10 | Approved |
| HLD-TECH-002 | WPF/XAML | Approved |
| HLD-TECH-003 | SQLite | Approved |
| HLD-TECH-004 | MSTest | Approved |
| HLD-ARCH-001 | Modular monolith, four layers | Approved |
| HLD-ARCH-002 | Domain independent of presentation and infrastructure | Approved |
| HLD-DI-001 | Microsoft.Extensions.DependencyInjection; constructor injection; no ServiceLocator in application logic | Approved |
| HLD-ARCH-005 | Separate test project for each production project | Approved |
| HLD-ARCH-006 | MVVM with internally implemented infrastructure | Approved |
| HLD-DEP-001 | Minimize external libraries; justify and approve exceptions | Approved |
| HLD-DATA-001 | Direct ADO.NET with Microsoft.Data.Sqlite; parameterized SQL | Approved |
| HLD-DOM-001 | Hybrid domain model: entities enforce own invariants; domain services handle cross-entity rules | Approved |

## 3. Solution structure and dependency rules

| Production project | Test project | Allowed production references |
|---|---|---|
| FinancialTracker.Domain | FinancialTracker.Domain.Tests | None |
| FinancialTracker.Application | FinancialTracker.Application.Tests | Domain |
| FinancialTracker.Infrastructure | FinancialTracker.Infrastructure.Tests | Application, Domain |
| FinancialTracker.Wpf | FinancialTracker.Wpf.Tests | Application, Domain; Infrastructure only in composition root |

Application interfaces define required persistence contracts; infrastructure implements them. Domain services contain no SQL, CSV parsing, or WPF references. ViewModels do not perform financial calculations or direct database access.

## 4. Dependency injection and lifecycle

Constructor injection is standard. The WPF startup composition root registers services and creates the root UI. Explicit scopes or operation-owned resources govern database work; scoped services shall not be captured by singletons. Connections, transactions, subscriptions, and cancellation resources have explicit owners. The container is disposed at shutdown.

**HLD-UX-001 (Approved):** Long-running or potentially blocking operations shall not freeze the UI and shall provide visible progress feedback (determinate when measurable, otherwise indeterminate), completion/error feedback, and cancellation where practical.

## 5. Domain modules and boundaries

| Module | Responsibility |
|---|---|
| Accounts | Stable account identity, ownership, configuration, account state |
| Transactions | Financial events, splits, classification, reconciliation state |
| Categories | Stable categories and hierarchy |
| Budgets | Annual versions, monthly allocations, category totals |
| Transfers | Linked account movements and transfer invariants |
| Investments | Securities, account holdings, purchase/sale activity, dated prices |
| PhysicalAssets | Real estate, land, precious metals, dated manual valuations |
| AssetAllocation | Bucket definitions, participation, assignment, aggregation |
| Reconciliation | Statements, matched activity, correction dependencies |
| Common | Shared value objects and domain identifiers |

Import parsing, database storage, and file backup are infrastructure concerns; application workflows coordinate them.

## 6. Asset, holding, and allocation design (proposed)

### 6.1 Independent concepts

- **Asset class:** cash, cash equivalent, fixed income, equity, mixed fund, real estate, precious metal, etc. Describes nature of asset, not investment horizon.
- **Net-worth participation:** determines whether a position or physical asset contributes to consolidated net worth; liabilities are deducted under the established financial rules.
- **Bucket participation:** participating with a single bucket, eligible but Unallocated, or intentionally Excluded. Excluded and Unallocated are distinct states.

### 6.2 Candidate entities and models

| Concept | Purpose |
|---|---|
| Account | Owns account identity and configuration; not a container of hard-coded bucket totals |
| Security / AssetDefinition | Identifies a financial instrument independently of where held |
| InvestmentHolding | Account-specific position in an instrument; derived quantity from opening position and activity |
| PhysicalAsset | Individually identifiable tangible asset |
| PhysicalAssetValuation | Dated, sourced estimate for a physical asset |
| InvestmentBucket | Defines one of three investment horizons |
| AllocationAssignment | Associates a bank balance source or investment holding with at most one bucket, or an explicit exclusion; exact representation TBD |
| AllocatablePosition | Immutable calculation input representing value from a holding or cash account, not necessarily persisted |

A 401(k) may contain multiple holdings assigned to different buckets. A target-date fund is treated as one holding with one user-selected bucket; fund composition is not modeled in this release. Bank balances participate without synthetic securities holdings. Physical real estate and silver are excluded from buckets by default but included in net worth when applicable.

### 6.3 Calculation invariants

- **HLD-ASSET-001:** Financial holdings and physical assets remain separate domain concepts where behavior differs.
- **HLD-ASSET-002:** Physical asset identity is separate from dated valuation records.
- **HLD-ALLOC-001:** Allocation is independent of account type and asset class.
- **HLD-ALLOC-002:** A participating holding has at most one bucket assignment.
- **HLD-ALLOC-003:** Totals aggregate participating values across accounts.
- **HLD-ALLOC-004:** Bank balances participate without artificial holdings.
- **HLD-ALLOC-005:** Historical values use eligible dated valuations per FIN-002; stale/missing indicators follow CDR-006.
- **HLD-ALLOC-006:** A source position contributes at most once to an allocation calculation.
- **HLD-ALLOC-007:** Eligible but unassigned positions are reported as Unallocated.
- **HLD-ALLOC-008:** Changing assignments does not change transaction or holding history.
- **HLD-ALLOC-009:** Net-worth inclusion and bucket participation are independent.
- **HLD-ALLOC-010:** Excluded values are omitted from bucket totals and percentage denominators.
- **HLD-NW-001:** Net worth aggregates eligible assets and liabilities without double counting, including joint ownership and brokerage cash.

**Proposed calculation services:** NetWorthCalculator and BucketAllocationCalculator accept supplied dated positions and values, apply policy, and return immutable results. Data retrieval is handled by application/infrastructure components.

## 7. Other financial aggregates (preliminary)

Account; Transaction owning its splits; Category; Budget owning versioned allocations; ReconciliationSession; InvestmentTransaction. Transfers remain linked account entries consistent with CD-010 and FIN-004. Do not silently replace this approved model with a general ledger or a single transfer record that loses required account entries.

## 8. Persistence and transaction integrity

ADO.NET repositories and focused mappers live in Infrastructure. SQL is parameterized; schema migrations are versioned. A financial operation that updates multiple records (such as a purchase/sale updating cash and holdings, or a manual transfer creating both entries) commits atomically or rolls back. SQLite financial representation must avoid floating-point monetary errors; precise storage/scaling policy remains for detailed design. Derived holdings and net-worth figures must be reproducible from authoritative activity and valuations.

## 9. Presentation and workflows

WPF uses MVVM with small in-house property notification and command primitives as needed. Dashboard presents net worth and bucket allocation as distinct views, with drill-down and visible stale/unallocated/excluded indicators. CSV import goes through review, normalization, duplicate assessment, domain validation, and accepted persistence, using the same financial rules as manual entry.

## 10. Verification strategy

Each production project has an MSTest project. Domain tests validate split totals, budget rollups, bucket inclusion/exclusion, no double counting, and valuation-date selection. Application tests verify orchestration and failure handling. Infrastructure tests use temporary SQLite databases for atomicity and migration behavior. WPF tests verify view-model state and progress/cancellation behavior without requiring database access for financial calculations.

## 11. Traceability and open decisions

| FRD requirement | HLD implementation |
|---|---|
| CD-006, FIN-003, FRD-ASSET-001 | Investments, holdings, dated valuations |
| FRD-ASSET-002/003 | PhysicalAssets and valuation records |
| CD-001/002, FRD-ASSET-004 | NetWorthCalculator, ownership and double-count rules |
| FRD-ASSET-005 | Independent asset classification |
| FRD-ALLOC-001/002/003 | Buckets, holding assignments, bank balance sources |
| FRD-ALLOC-004/005/006/007/008 | BucketAllocationCalculator and explicit participation states |
| CD-010, FIN-004 | Linked transfer entries, atomic persistence |

**Pending:** transaction representation detail; credit-card signed internal convention; allocation assignment persistence shape; historical changes to bucket assignment; precise monetary storage scale; service lifetimes per operation; specific valuation freshness thresholds. These are not approved by implication.

## 12. Revision history

- **0.5 working draft:** First consolidated HLD generated from the architectural decisions in design discussions; includes the proposed asset classification/net-worth/bucket separation. The HLD as a whole remains unapproved.
