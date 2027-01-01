# Financial Tracker 1.0: High-Level Design

| Document control | Value |
|---|---|
| Document ID | HLD-001 |
| Version | 2.0 |
| Status | Approved architectural baseline; detailed design remains controlled |
| Application | Financial Tracker 1.0 (prior application: Revision 0) |
| Baseline date | December 29, 2026 |
| Governing standards | SES-001, approved |
| Functional baseline | ConceptualDesign.md (FRD); asset/allocation amendments to be reconciled with authoritative FRD |

> **Decision control:** `Approved` means expressly accepted during design discussions. `Proposed` means not yet approved. `Open` means unresolved. No coding agent may implement a proposed or open domain design without a separate authorized assignment. This document is the approved high-level architectural baseline. Unresolved detailed-design matters are explicitly identified and are not authorization to invent implementation details.

## 1. Purpose and Scope

Define how Financial Tracker 1.0 will satisfy the functional requirements through a maintainable, testable, modular desktop architecture. Preserve financial correctness, explicit responsibilities, and strict separation between domain logic, application workflows, presentation, and infrastructure. Detailed class implementations, database schema, and UI layouts are out of scope at this stage.

## 2. Approved Technology Baseline

| Area | Decision | Status |
|---|---|---|
| Language/runtime | C# / .NET 10 | Approved |
| Desktop UI | WPF and XAML | Approved |
| Database | SQLite | Approved |
| Data access | Direct ADO.NET via Microsoft.Data.Sqlite; no ORM | Approved (HLD-DATA-001) |
| Dependency injection | Microsoft.Extensions.DependencyInjection, constructor injection | Approved |
| Tests | MSTest | Approved |
| MVVM | Internally implemented, no third-party MVVM toolkit | Approved |
| External packages | Avoid unless genuinely necessary and explicitly justified | Approved (HLD-DEP-001) |

### 2.1 Solution structure

A modular monolith with four production projects, each having its own test project:

- `FinancialTracker.Domain` / `FinancialTracker.Domain.Tests`
- `FinancialTracker.Application` / `FinancialTracker.Application.Tests`
- `FinancialTracker.Infrastructure` / `FinancialTracker.Infrastructure.Tests`
- `FinancialTracker.Wpf` / `FinancialTracker.Wpf.Tests`

| Production project | Permitted production project references |
|---|---|
| Domain | None |
| Application | Domain |
| Infrastructure | Application, Domain |
| Wpf | Application, Domain, Infrastructure (composition root) |

Tests may reference projects needed to test their scope; production projects never reference tests. Domain logic is independent of WPF, SQLite, and CSV infrastructure. Dependency direction and project references are enforceable architecture constraints.

## 3. Cross-Cutting Architectural Rules (Approved)

- **HLD-DI-001:** Use constructor injection. ServiceLocator is prohibited in domain, application, infrastructure, and presentation logic; the WPF composition root may resolve the initial object graph.
- The WPF startup boundary owns DI registration and service-provider disposal. Dependencies and service lifetimes are explicit. Avoid singleton capture of scoped services and circular dependencies.
- **HLD-LIFE-001–006:** Disposable resources have clear owners; ViewModels do not retain database connections; subscriptions and owned resources are released; lengthy operations support cancellation where practical; shutdown disposes owned services; lifetimes must be compatible.
- **HLD-UX-001:** Long-running operations must not block the UI and must show appropriate in-progress feedback (determinate progress when measurable, otherwise indeterminate). Show completion, cancellation, and failure accurately.
- Apply SES-001: SOLID, especially single responsibility; small focused methods/classes; one type per file; complete XML headers; no more than two method parameters unless a cohesive parameter object is justified; tests and static analysis.
- Financial precision and exact storage rules are approved in Section 28; implementation mappings must conform to them.
- SQL is parameterized; related financial writes are atomic; schema migrations are versioned. Repositories and mapping belong in Infrastructure. No generic repository framework without demonstrated need.
- Approved initial custom MVVM concepts: `ViewModelBase`, `RelayCommand`, `AsyncRelayCommand`. UI-thread affinity and cancellation/error reporting are documented implementation concerns. ViewModel-first navigation is approved in Section 20; implementation details remain to be specified.

## 4. Domain Model Strategy (Approved Foundation)

**Hybrid domain model:** entities enforce their own invariants; domain services handle rules involving multiple entities; application services coordinate workflows and transactional persistence. Domain objects do not execute SQL or interact with WPF. Avoid gratuitous interfaces and abstractions.

### 4.1 Proposed logical modules

| Module | Responsibility | Status |
|---|---|---|
| Accounts | Financial account identity and configuration | Proposed detail |
| Transactions | Account movements and financial classifications | Core model approved |
| Transfers | Linked account movements | Core concept approved |
| Categories | Income/expense hierarchy | Proposed detail |
| Budgets | Allocations and actuals | Functional rules established; details proposed |
| Investments | Securities, holdings, activities, valuations | Proposed detail |
| PhysicalAssets | Real estate, metals, tangible assets | Concept established; details proposed |
| AssetAllocation | Three-bucket investment horizon classification | Concept established; details proposed |
| Reconciliation | Statement verification and corrections | Partial design |
| Common | Shared financial value objects | Proposed detail |

CSV import is an infrastructure/application workflow, not a separate domain entity family. Imported and manually entered transactions use identical domain rules.

### 4.2 Candidate entities/value objects (not yet authorized for implementation)

`Account`, `AccountTransaction`, `FinancialComponent`, `TransactionSplit` (whether distinct from components is open), `Category`, `Budget`, `BudgetAllocation`, `Security`, `InvestmentHolding`, `InvestmentActivity`, `PhysicalAsset`, `PhysicalAssetValuation`, `InvestmentBucket`, `ReconciliationSession`; `Money`, `DateRange`, `AccountId`, `TransactionId`, `FinancialEventId`.

Identity, aggregate ownership, mapping, and exact property sets require detailed design. An account's balance derives from opening state and authoritative activity, as approved in Section 24. Historical financial meaning must be preserved.

## 5. Assets, Net Worth, and Investment Buckets

**Established functional separation:**

1. **Asset classification** describes what an asset is (cash, cash equivalent, fixed income, equity, mixed fund, real estate, precious metal, etc.).
2. **Net-worth participation** determines whether an asset or liability contributes to consolidated financial position.
3. **Investment allocation participation** determines whether an asset participates in the three-bucket strategy and its assignment.

The three concepts are independent. An investment account can hold multiple securities and holdings in different buckets. The same security held in two accounts can have different assignments. A holding has **at most one bucket**; percentage splits of one holding are not required. A bank balance may participate without an artificial investment holding.

| Bucket | Intended investment horizon |
|---|---|
| 1 | One year or less |
| 2 | More than one year through five years |
| 3 | More than five years |

Buckets express intended use/horizon, not necessarily security maturity or stock/bond/cash composition. Target-date fund composition is not modeled as split buckets. Eligible holdings lacking assignment are **Unallocated**; assets intentionally outside the strategy are **Excluded**. House, land parcels, and physical silver contribute to net worth but are excluded from bucket allocation by default. Excluded values are omitted from allocation denominators. Do not double-count account balances and underlying holdings; net-worth and bucket calculations need consistent valuation rules/dates.

### 5.1 Proposed traceable design rules

- HLD-ASSET-001–002: Distinguish physical assets from financial holdings; track physical asset valuation history separately from identity.
- HLD-ALLOC-001–010: Account-independent, single-bucket holding assignments; bank-balance participation; cross-account aggregation; consistent valuation; no double counting; explicit unallocated/excluded distinction; bucket changes do not alter transactions; net-worth inclusion independent of bucket inclusion.
- HLD-NW-001: Consolidate assets and liabilities without double counting.

These requirement IDs were proposed in discussion and are **not blanket approval of all detailed entity choices**. The corresponding FRD amendments must be reconciled with the authoritative ConceptualDesign.md.

## 6. Approved Account Transaction Architecture

**Account-centric model:** one `AccountTransaction` represents a movement affecting one account. Related movements and specialized investment/liability records may share `FinancialEventId`, which is a relationship identifier rather than necessarily a persisted `FinancialEvent` aggregate. This avoids imposing a full double-entry general ledger.

### 6.1 Core concepts

| Concept | Responsibility | Status |
|---|---|---|
| `AccountTransaction` | One account-level movement | Approved (HLD-TXN-016) |
| `FinancialEventId` | Correlates related financial records | Approved (HLD-TXN-017) |
| `TransactionKind` | High-level financial purpose | Approved (HLD-TXN-018–026) |
| `FinancialComponent` | Economic treatment of part of an account movement | Approved concept |
| `ComponentKind` | Treatment of component | Approved six values (Section 25) |
| `AccountMovementDirection` | Increase/decrease of recorded account balance | Approved (HLD-COMP-017) |
| `ComponentDirection` | Increase/decrease of quantity identified by ComponentKind | Approved (HLD-COMP-018–026 direction semantics) |

`TransactionKind` and detailed financial components must be consistent; a transaction's amount/direction does not alone determine budget impact.

### 6.2 Approved TransactionKind values

`Income`, `Expense`, `Transfer`, `InvestmentPurchase`, `InvestmentSale`, `InvestmentIncome`, `Adjustment`, `Composite`.

`Composite` is approved as a `TransactionKind` on `AccountTransaction` and requires at least two distinct economic treatments (Section 25). Ordinary category splits do not make an expense Composite. Specialized investment activity may have fees without being reclassified Composite.

### 6.3 Mandatory component and magnitude rules

- **HLD-COMP-015:** Every `AccountTransaction` owns **one or more** financial components, including simple transactions.
- **HLD-COMP-016:** All transaction and component monetary amounts are **nonnegative magnitudes**; effects are determined explicitly, not by a signed amount.
- **HLD-COMP-017:** Each account transaction has `AccountMovementDirection` = `Increase` or `Decrease`.
- **HLD-COMP-018:** Each component has `ComponentDirection` = `Increase` or `Decrease`, describing the economic quantity named by `ComponentKind`, independently of account direction.
- **Fundamental invariant:** `AccountTransaction.Amount == Sum(AccountTransaction.Components.Amount)` for every account transaction. No component-free transactions.
- The `ComponentKind` candidates are `Income`, `Expense`, `Transfer`, `LiabilityPrincipal`, `Escrow`, `InvestmentPrincipal`; the exact enumeration and validation matrix are approved in Section 25.
- Investment quantities are maintained by investment activity, not inferred from investment principal components. Refunds/reversals use explicit direction.

Examples: grocery purchase: account decrease, expense component increase. Grocery refund: account increase, expense component decrease. Mortgage checking payment of 1,600: components 800 liability principal decrease, 600 expense increase, 200 escrow increase; separate associated records must avoid double-counting.

### 6.4 Gross internally, net externally (Approved: Option C)

- **HLD-TXN-027:** Opposing cash effects within an economic event are represented as separate gross `AccountTransaction` records, not offset within one component sum.
- **HLD-TXN-028–029:** Related records share a `FinancialEventId`; each account transaction independently satisfies the component-sum invariant.
- **HLD-TXN-030–032:** Presentation can group related movements, display combined **account-specific net effect**, and provide drill-down into underlying movements/components.
- **HLD-REC-001–003:** A statement entry may match multiple related account transactions; reconcile their combined effect for the relevant account; `FinancialEventId` is not a statement-entry identifier.

Example: sale proceeds 1,000 and fee 5 become separate account movements (increase 1,000; decrease 5), sharing an event ID; UI may show net proceeds 995. This avoids changing the component-sum invariant.

### 6.5 Transfers, credit cards, investments

- Internal transfers have explicitly linked account entries and do not create ordinary budget income/expense. Manual creation is atomic; imported counterparts may be pending without fabricated entries.
- Credit-card purchases are expenses; payments are transfers and must not double-count prior itemized spending. Liability balance conventions are approved in Section 24.
- Investment purchases/sales coordinate cash and holding quantity changes atomically. Principal is not ordinary spending/income; separately recognized fees may be expenses. Reinvested dividends preserve both income and acquisition without duplicate cash effect.
- Account transaction dates determine budget reporting periods; source of entry (manual or CSV) does not change financial meaning.

## 7. Reconciliation (Partial Design)

A reconciliation session records statement context and verified account activity. Reconciled records cannot be silently altered. Corrections affecting completed reconciliations must reopen or otherwise explicitly invalidate affected reconciliation results while preserving history. Imported transfer candidates may be unmatched. Statement-to-internal matching may be one-to-many for gross movements and must use account-specific net effect. The reconciliation lifecycle and audit approach have since been approved in Section 14; downstream invalidation algorithms and statement matching details remain open.

## 8. Budget and Category Rules (Functional Baseline, Detailed Design Pending)

- Categories support a parent/child hierarchy with cycle prevention.
- Parent budget amounts are **calculated from child allocations**, not independently edited.
- Budget actuals use one authoritative transaction/component classification path regardless of CSV or manual origin.
- Transfers and credit-card payments do not count as new expenses.
- Budget presentation supports collapsible high-level category rows and drill-down.
- The budget calculation architecture is approved in Section 17; implementation contracts and detailed calculations remain to be designed.

## 9. Infrastructure and Application Workflows (Partial Design)

- Application layer coordinates operations; domain enforces financial invariants; Infrastructure performs parameterized ADO.NET access and atomic persistence.
- Proposed infrastructure responsibilities: connection creation, focused repositories, mapping, migrations, and transaction/unit-of-work coordination. Architectural requirements are approved in Sections 18 and 19; final DDL and implementation types remain open.
- CSV import workflow concept: parse, normalize, detect **potential** duplicates, validate, request decisions, and persist. Do not reject legitimate same-day/same-amount transactions merely because they resemble duplicates.
- Long-running imports, maintenance, backup, and other blocking workflows provide UI feedback and cancellation where practical.
- No financial domain implementation is authorized solely by this draft.

## 10. Outstanding Design Decisions

| Priority | Topic | Status |
|---|---|---|
| 1 | Transaction corrections, deletion/voiding, audit history, linked-event consistency | Open; next design session |
| 2 | Reconciliation lifecycle, reopening, statement matching | Open |
| 3 | Exact `ComponentKind` values and permitted kind/direction combinations | Proposed |
| 4 | `Composite` ownership and financial-component aggregate boundaries | Open |
| 5 | Account, asset, holding, and category aggregate boundaries | Open |
| 6 | Investment activity, valuation, precision, and cost basis boundaries | Open |
| 7 | Budget actuals and allocation service design | Open |
| 8 | SQLite schema, decimal encoding, migrations, repository/unit-of-work design | Open |
| 9 | Application use cases, import matching and correction workflows | Open |
| 10 | WPF navigation, ViewModels, presentation state, reporting | Open |
| 11 | Logging, backup/restore, error policies, configuration | Open |
| 12 | FRD amendment reconciliation and formal HLD approval | Open |

## 11. Implementation and Governance Notes

- AGENT-001: solution foundation accepted and merged per user report.
- AGENT-002: DI startup/shutdown implemented and reviewed; SES-001 metadata correction reported.
- AGENT-003: custom MVVM infrastructure implemented and revised; final acceptance/merge status is not asserted here.
- HLD architectural approval is distinct from implementation acceptance. Agents must follow `AGENTS.md`, SES-001, and individually approved HLD decisions.

## 12. Revision History

| Version | Change | Status |
|---|---|---|
| 0.1–0.6 | Iterative architectural and transaction design decisions recorded in discussion | Working drafts |
| 0.7 | Consolidated approved decisions, proposed details, and open questions into `HLD.md`; corrected application name to Financial Tracker 1.0 | Working draft |

**Next planned design subject:** Cross-cutting services, remaining detailed-design decisions, and consolidation of FRD traceability.


---

## 13. Transaction Corrections and Audit History (Approved, HLD 0.8)

**HLD-COR-001 through HLD-COR-015: Approved.** Transactions remain editable through controlled correction workflows, with immutable complete before-and-after snapshots, reasons, timestamps, and sequential revisions. Transaction identity is immutable. Normal deletion is replaced by audited voiding; restoration is permitted through audited validation. Lifecycle state (Active/Voided) is independent of clearance and reconciliation. Voided records remain traceable and are excluded from active financial calculations.

Corrections must preserve component-sum, direction, investment, liability, and linked-event invariants. Related changes and audit records are committed atomically. Reconciled activity cannot be changed silently: the user must acknowledge affected reconciliations before correction. Original completed results remain traceable. Original CSV provenance is preserved independently from editable fields; reimport never silently overwrites user corrections. Optimistic concurrency uses revision numbers. Proposed implementation candidates include immutable `TransactionSnapshot` and `TransactionRevision` records; exact class boundaries remain detailed design.

## 14. Reconciliation Lifecycle (Approved, HLD 0.9)

**HLD-REC-004 through HLD-REC-018: Approved.** Each `ReconciliationSession` belongs to one account. Its controlled states are `InProgress`, `Completed`, `Reopened`, `Abandoned`. Clearance status (`Uncleared`, `Cleared`, `Reconciled`) remains distinct from session history. Explicit statement membership is independent of transaction date; outstanding earlier transactions may clear in a later period.

Completion requires a zero statement difference, valid membership, and atomic persistence of transaction status and immutable verification history. A transaction must not be included in multiple completed reconciliations for the same account. Matching one statement entry to multiple related internal gross transactions is supported, using account-specific net effect. Corrections affecting completed sessions require acknowledgment and reopening; downstream dependent sessions must be invalidated where necessary. Reconciliation revisions preserve historical completed results. Optimistic concurrency applies. Abandoned sessions do not establish verified balances. **Open detail:** algorithm for propagating invalidation across subsequent sessions.

## 15. Account and Asset Aggregate Boundaries (Approved, HLD 1.0)

**HLD-ACC-001–005, HLD-HOLD-001–003, HLD-SEC-001, HLD-ASSET-003–005, HLD-NW-002–004, HLD-ALLOC-011, HLD-AGG-001–002: Approved.**

- `Account` owns identity/configuration, currency, type, lifecycle, and opening balance, but not all transactions or holdings. Current balances derive from opening balances and authoritative account transactions. Asset and liability balance conventions are explicit.
- `InvestmentHolding` identifies an account/security relationship and its optional bucket assignment. Quantity derives from investment activity, not an independently editable total. `Security` identifies instrument properties; bucket assignment does not belong to Security.
- `PhysicalAsset` is independent of financial accounts; separate historical valuation records cover real estate, precious metals, and other tangible property.
- Conventional credit cards, mortgages, and loans use liability-type Accounts. A separate Liability aggregate is deferred unless a real need emerges.
- Brokerage cash and securities are distinct nonoverlapping valuation components. Institution-reported aggregate totals are not added again to their underlying cash and holdings. Valuations use consistent as-of rules. Cross-aggregate references generally use stable IDs; related financial writes are atomic.

## 16. Investment Activity and Valuation (Approved, HLD 1.1)

**HLD-INV-001 through HLD-INV-020: Approved.** `InvestmentActivityKind` comprises `Purchase`, `Sale`, `Reinvestment`, `TransferIn`, `TransferOut`, `QuantityAdjustment`. Activities reference holdings and `FinancialEventId`; quantities are nonnegative decimal magnitudes with explicit increase/decrease direction. Holding positions derive from active activity. Short positions are outside initial scope.

Purchases/sales coordinate cash and quantity changes atomically. Principal is not ordinary budget income/expense; fees are separately identified. Reinvested distributions preserve both income and acquisition without duplicate cash effects. In-kind transfers preserve consolidated ownership quantity. Security valuations are independent of holdings, historically retained, and distinguish valuation effective date from recording timestamp. Market value uses security-specific price conventions (`PerUnit` or `PercentOfFaceValue`). As-of reports select the latest applicable valuation on or before the reporting date; stale values are flagged rather than silently excluded. Bucket totals use market values. Corrections preserve audit and linked-event consistency. Comprehensive tax-lot/capital-gains accounting is deferred.

## 17. Budget Calculation Architecture (Approved, HLD 1.2)

**HLD-BUD-001 through HLD-BUD-020: Approved.** `Budget` owns its period and allocations. Editable planned amounts are assigned only to leaf categories; parent planned totals roll up descendant leaf allocations. Categories enforce valid income/expense hierarchy and prohibit cycles. Budget actuals derive **only from active FinancialComponents**, using `ComponentKind` and `ComponentDirection`, never from raw account movement magnitudes. Income/expense decreases reverse actuals; transfers, investment principal, liability principal, and escrow movements are excluded from ordinary budget actuals.

Budget reporting uses `AccountTransaction.TransactionDate`. Imported and manual transactions follow identical rules. Voided records are excluded; corrected/restored current active records determine results. Uncategorized income/expense components remain visible in totals. Parent actuals roll up leaf actuals. Results are immutable calculation objects; no independently persisted actual totals or parent totals initially. Income and expense variances follow their respective meanings. Presentation controls expansion/collapse, not calculations.

## 18. SQLite Persistence and Schema Architecture (Approved, HLD 1.3)

**HLD-DB-001 through HLD-DB-025: Approved.** One authoritative normalized SQLite database, preferring STRICT tables where practical; direct ADO.NET using Microsoft.Data.Sqlite. Stable GUID identities, enforced foreign keys, parameterized SQL, controlled historical deletion, exact financial representations, explicit connection/transaction ownership, optimistic concurrency via revision numbers, and focused repositories sharing a Unit of Work transaction. Schema migrations are ordered, versioned, atomic where possible, tested, and recoverable. Integration tests run against actual SQLite.

**Four approved decisions:**

1. One normalized SQLite database with STRICT tables where practical.
2. Hybrid exact storage: scaled INTEGER for ordinary monetary amounts; canonical decimal TEXT for investment quantities and unit prices. Exact scales, rounding, overflow, and conversion policies are approved in Section 28.
3. Normalized current financial records plus versioned JSON before/after snapshots for immutable audit history.
4. Focused repositories and explicit Unit of Work, without a generic repository framework.

Logical table families include institutions/accounts, account transactions/components, categories/budgets/allocations, securities/holdings/activities/valuations, physical assets/valuations, investment buckets, reconciliation sessions/entries/revisions, transaction revisions, and import provenance. Calculated balances, holding quantities, market values, budget actuals, and parent totals are not independently authoritative stored totals. A lightweight `FinancialEvents` table is **approved and required** (Section 27); final DDL, index definitions, and migration scripts are pending.

### 18.1 Reference / Check Number (FRD approved; HLD mapping proposed)

`AccountTransaction` supports an optional text `ReferenceNumber` (preserving leading zeros), without a global uniqueness constraint. The UI label is **Reference / Check Number**. Import provenance preserves original imported references. Duplicate detection considers reference numbers but never rejects otherwise legitimate same-date/same-amount checks automatically. FRD-TXN-001–005, FRD-IMP-001–006, and FRD-UI-001 are approved; HLD-TXN-033–035 and HLD-IMP-001–004 remain proposed pending explicit HLD approval.

## 19. Application Services and Workflows (Approved, HLD 1.4)

**HLD-APP-001 through HLD-APP-023: Approved.** Organize the Application layer by domain and individual use case, with implementation, request, and result types colocated. Each use case coordinates a focused operation, does not duplicate domain rules, and defines explicit inputs, results, persistence boundaries, expected failures, and tests. Use cohesive immutable request/result contracts where they add clarity; do **not** require bespoke objects for every method. C# records are preferred when their semantics fit. Shared types move to common locations only when actually shared.

Typical use cases: create/correct/void/restore transactions; create/match transfers; manage accounts/categories/budgets; purchase/sell/transfer securities; manage physical assets; start/update/complete/reopen reconciliation; import; and read-only reports.

User acknowledgment workflows (notably reconciled corrections) separate impact evaluation from execution; final execution reloads and revalidates versions and invariants, without holding database transactions open for user dialogs. CSV import separates parse, analyze, review, commit. A session may retain valid records and review-needed records; accepted records can be committed selectively, while each financial event remains atomic. Duplicate warnings require judgment. Long-running workflows support cancellation and progress reporting without WPF dependencies. Explicit results distinguish validation/business conflicts from unexpected infrastructure errors. Constructor injection, compatible service lifetimes, and MSTest coverage are mandatory.

### 19.1 Approved vertical organization example

```text
FinancialTracker.Application/
  Transactions/
    CreateTransaction/
      CreateTransaction.cs
      CreateTransactionRequest.cs
      CreateTransactionResult.cs
    CorrectTransaction/
      CorrectTransaction.cs
      CorrectTransactionRequest.cs
  Investments/
    PurchaseSecurity/
  Reconciliation/
    CompleteReconciliation/
```

## 20. WPF Presentation Architecture (Approved, HLD 1.5)

**HLD-UI-001 through HLD-UI-026: Approved.** This section records the approved presentation architecture and its associated functional UI requirements.

### 20.1 Shell and feature structure (HLD-UI-001–004, 013)

`MainWindow` is a **simple presentation shell**, arranging separate menu/navigation, header where needed, active content region, and status bar. It contains no financial logic, database access, feature-specific workflow, or application-wide control styles. Code-behind is limited to genuine WPF window behavior. Views and ViewModels are colocated in **feature-oriented folders**, not giant type-based Views/ViewModels directories. ViewModels manage presentation state and commands and invoke Application use cases, never SQL, repositories, business calculations, ServiceLocator, or WPF control manipulation. Navigation is minimal and ViewModel-first, with `ContentControl` and DataTemplates; avoid premature navigation stacks or routing frameworks.

### 20.2 Centralized styling (HLD-UI-005, 011–012)

**Mandatory agent rule:** Reusable control styles, templates, typography, spacing, brushes, and other design tokens belong in shared XAML Resource Dictionaries. Feature UserControls reference these resources; they must not independently redefine standard Button, TextBox, ComboBox, DataGrid, ListView, navigation, or typography styles. Local styles require documented justification and explicit approval. Theme-dependent visual properties use dynamically replaceable resources (`DynamicResource`); Light and Dark dictionaries expose consistent keys. Shared resource keys are semantic (for example `SurfaceBrush`, `PrimaryTextBrush`, `AccentBrush`). Do not hard-code theme colors in feature views.

Suggested organization, created incrementally:

```text
FinancialTracker.Wpf/
  Shell/
    MainWindowViewModel.cs
    NavigationMenuView.xaml
    StatusBarView.xaml
  Features/
    Dashboard/
    Accounts/
    Transactions/
    Budgets/
    Investments/
    Reconciliation/
    Reports/
  Presentation/
    Mvvm/
    Navigation/
    Behaviors/
  Resources/
    Styles/
    Themes/
      Light.xaml
      Dark.xaml
    Templates/
```

### 20.3 Themes and settings (HLD-UI-006–010)

Three user-selectable modes: `Light`, `Dark`, `System`; **System is the default** for a new installation. Selected mode and effective Light/Dark appearance are distinct. System follows the Windows application theme preference, including changes while running. Theme changes apply without restart and preserve the active workflow. The selected mode persists across sessions in application preferences, separately from financial records (a small JSON settings file is the proposed mechanism). A focused theme service resolves and applies resources; a separate settings service handles persistence. Apply the saved theme before displaying the main window where practical to avoid visual flashing.

### 20.4 List zoom (HLD-UI-020–022, 026)

Data-oriented lists (such as transaction registers, holdings, budgets, and reconciliation lists) support **Ctrl + Mouse Wheel** to zoom text, row dimensions, headers, and spacing. Wheel input without Ctrl retains normal scrolling. **Ctrl + 0** resets the focused list to 100%. List zoom is independent of window scaling, theme, and other lists. User-selected zoom levels persist **per major list** between sessions. Initial range: **75%–200%**, with 10-percentage-point steps and 100% explicitly reachable. The zoom behavior is shared presentation infrastructure (for example `ListZoomBehavior`), **not** duplicated in feature UserControls. Prefer scaling list typography/layout rather than transforming the entire DataGrid; preserve virtualization, selection, and scrolling. Exact step behavior at non-step-aligned endpoints is detailed design.

### 20.5 Windows DPI and multi-monitor behavior (HLD-UI-023–025)

The application shall be Windows **per-monitor DPI-aware (V2 where supported)** and usable at **100%, 125%, 150%, and 200%** Windows scaling, including 4K displays at 150%. Use WPF device-independent layout and adaptive panels; avoid fixed physical-pixel positioning, clipped labels, and unusable dialogs. Moving between monitors with differing scale settings must not require restarting. Windows DPI scaling and list zoom are independent: **never multiply dimensions by DPI a second time when WPF already applies it**. Explicitly verify DPI configuration and test multi-monitor transitions.

### 20.6 Feedback, dialogs, lifecycle, accessibility (HLD-UI-014–019)

The shell status bar provides consistent application-level operation status, progress (determinate or indeterminate), completion/failure, and cancellation affordances; features may additionally show contextual feedback. ViewModels use presentation abstractions for dialogs/acknowledgment, not direct MessageBox construction. Shell ViewModels live for the shell lifetime; feature/dialog ViewModels are created as needed, with explicit subscription/disposal and cancellation ownership. WPF tests cover navigation, theme persistence and switching, zoom, command behavior, and shell status; WPF-dependent tests use appropriate STA execution. Keyboard navigation, visible focus, sufficient contrast in both themes, non-color-only meaning, and resizing accessibility are required.

### 20.7 FRD traceability

The following **user-visible FRD requirements were approved for incorporation** into `ConceptualDesign.md`:

- **FRD-UI-002–005:** Light/Dark/System theme selection, OS-following behavior, persistence, and live switching.
- **FRD-UI-006–009:** Ctrl+wheel list zoom, ordinary wheel scrolling, Ctrl+0 reset, independent per-list persistence.
- **FRD-UI-010–011:** Windows display scaling (including 150%) and mixed-DPI multi-monitor usability.

This HLD controls implementation; the FRD controls expected behavior.

## 21. Current Open Detailed-Design Items

- Exact `ComponentKind` enumeration and valid kind/direction combinations; precise ownership of `Composite`.
- Monetary scales, currency precision, investment price/quantity conversion and rounding, and overflow rules.
- Final SQLite DDL, constraints, migration scripts, and whether to persist a lightweight `FinancialEvents` table.
- Downstream reconciliation invalidation algorithm and detailed statement matching.
- Import batch/provenance schema and duplicate-scoring/matching rules; reference-number HLD amendment approval.
- Presentation implementation details: theme resource keys and settings file location, list zoom step behavior, DPI manifest verification, navigation lifecycle.
- Cross-cutting architecture is approved in Section 23; implementation settings and full FRD traceability reconciliation remain outstanding.

## 22. Revision History Update

| Version | Change | Status |
|---|---|---|
| 0.8 | Transaction corrections and immutable audit snapshots | Approved section |
| 0.9 | Reconciliation lifecycle and history | Approved section |
| 1.0 | Account, holding, security, physical asset aggregate boundaries | Approved section |
| 1.1 | Investment activity and valuation | Approved section |
| 1.2 | Budget calculation architecture | Approved section |
| 1.3 | SQLite schema architecture and persistence policies | Approved section |
| 1.4 | Application use cases and vertical folder organization | Approved section |
| 1.5 | WPF shell, centralized styles, themes, persistent list zoom, DPI awareness | Approved section; overall HLD remains working draft |

**Next planned design subject:** Controlled detailed design, FRD traceability, and scoped implementation planning.



### 23. Cross-Cutting Services (Approved, HLD 1.6)

**HLD-XC-001 through HLD-XC-018: Approved**, including the four architectural decisions. Cross-cutting capabilities remain small, focused, and layer-appropriate. The Domain layer has no WPF, database, file-system, or logging-framework dependencies. Application workflows depend on contracts; Infrastructure provides file/database mechanisms; WPF handles user interaction.

- **Logging:** Structured operational diagnostics for failures, startup, migrations, import, and backup/restore. UTC timestamps and correlation where useful. Logs are not immutable financial audit history. Do not expose raw financial or personally sensitive data by default; failures in diagnostics must not compromise financial transactions.
- **Settings:** User preferences, including selected theme and per-list zoom, are stored independently of financial records, with validated defaults and safe persistence. A small versioned JSON file is a proposed mechanism; precise path and schema remain detailed design.
- **Backup/restore:** Create consistent SQLite snapshots; validate backup completion, restore integrity and schema compatibility; require explicit acknowledgment before destructive restoration; preserve recoverability of the previous database when feasible. Show progress/busy state and safe cancellation. Prefer the SQLite backup capability available through Microsoft.Data.Sqlite rather than copying a live database file.
- **Errors:** Distinguish validation, business conflicts, cancellation, and unexpected infrastructure failures. Never report success before commit. WPF presents actionable safe messages; sensitive diagnostic details are not displayed to ordinary users.
- **Security:** Validate untrusted files, paths, and input; parameterize SQL; avoid unnecessary exposure of financial data. No unapproved telemetry, cloud sync, or external transmission.
- **Lifecycle:** Validate configuration/database compatibility during startup. On shutdown stop new work, safely finish/roll back transactions, release resources, and dispose owned scopes and service provider. Background work must not mutate WPF-bound state off the UI thread.
- **Testing:** Focused unit tests and real SQLite integration tests cover settings, failure handling, backups, restore/recovery, and cancellation; WPF tests cover user-facing feedback.

**Deferred details:** logging location/retention, exact settings schema/path, backup scheduling/retention/encryption, and recovery UI. These are not implied approvals.

### 24. Account Balance Conventions (Approved)

**HLD-BAL-001 through HLD-BAL-011: Approved.** Every account balance is calculated as **OpeningBalance + increases - decreases** using active transactions through the requested effective date. Transaction and component amounts are nonnegative magnitudes; calculated account balances may be positive, zero, or negative. `AccountMovementDirection` is independent of account classification.

`AccountBalanceType` is `Asset` or `Liability`, distinct from product-specific `AccountType`. The balance calculator applies one arithmetic rule without knowing whether the account is a checking account, credit card, or loan. Net-worth calculation adds signed asset balances and subtracts signed liability balances; a negative liability balance therefore increases net worth. Changes in balance classification require controlled validation. Brokerage account total values combine nonoverlapping cash positions and security holdings. Proposed immutable `Money` and signed `AccountBalance` value objects are distinct.

### 25. ComponentKind and ComponentDirection Validation (Approved)

**HLD-COMP-029 through HLD-COMP-043: Approved.** `ComponentKind` comprises exactly six initial values: `Income`, `Expense`, `Transfer`, `LiabilityPrincipal`, `Escrow`, `InvestmentPrincipal`. `ComponentDirection` is `Increase` or `Decrease` and describes the quantity identified by the kind, not necessarily the owning account's balance direction.

| ComponentKind | Increase | Decrease | Ordinary budget impact |
|---|---|---|---|
| Income | Recognize income | Reverse income | Income only |
| Expense | Recognize expense | Reverse expense | Expense only |
| Transfer | Receive transferred value | Send transferred value | None |
| LiabilityPrincipal | Increase outstanding principal | Reduce outstanding principal | None |
| Escrow | Increase escrow balance | Reduce escrow balance | None automatically |
| InvestmentPrincipal | Acquire investment value | Dispose of investment value | None |

Income/Expense require compatible categories or explicit Uncategorized treatment. Transfer requires linked or pending transfer context. LiabilityPrincipal requires a liability reference; Escrow requires a defined escrow balance; InvestmentPrincipal requires associated investment activity. `TransactionKind`/`ComponentKind` combinations must be validated. `Composite` is a `TransactionKind` on `AccountTransaction` with at least two distinct economic treatments; ordinary category splits do not make it Composite. Opposing cash effects use separate gross account transactions. Components describe financial treatment; **AccountTransactions remain authoritative for account balances**, and InvestmentActivities for holding quantities. Cross-aggregate validators must prevent applying an economic effect twice. Exact validation implementation remains detailed design.

### 26. Brokerage Sweep Cash Representation (Approved)

**HLD-INV-021: Approved.** Symbol-identified money market sweep positions are `InvestmentHolding` objects referencing `Security`. Their quantity and market valuation contribute to net worth and the selected investment bucket, ordinarily Bucket 1 if so assigned. The same value must not also be included as a separate brokerage cash balance. Genuine additional unsettled or uninvested cash may be separately represented if nonoverlapping. Purchases, sales, dividends, and fees must keep sweep activity and associated account transactions consistent without duplicate valuation effects.

### 27. FinancialEvent Relationships (Approved)

**HLD-EVT-001 through HLD-EVT-016: Approved.** Every new `AccountTransaction` and `InvestmentActivity` belongs to exactly one `FinancialEvent`. Components inherit membership from their owning transaction. `FinancialEvent` is a **lightweight persisted coordination entity**, not a large aggregate or an additional source of financial value. A dedicated `FinancialEvents` table is required, superseding the prior deferral. Stable `FinancialEventId` is not a statement-entry identifier.

`FinancialEventKind`: `Ordinary`, `Transfer`, `Investment`, `LiabilityPayment`, `Adjustment`. `FinancialEventStatus`: `Active`, `Pending`, `Voided`. A Pending event can contain active, financially effective account transactions (for example, an imported unmatched transfer). Record-level validation enforces local invariants; event-level validation checks linked transfers, liability movements, investment and sweep effects without duplicating local validation. Event and affected record revisions use optimistic concurrency. Corrections load associated records, revalidate, preserve audit/reconciliation history, and commit atomically. Event records retain historical identity and are not normally physically deleted. Event status alone does not determine whether individual transactions count toward balances.

### 28. Financial Precision and Exact Storage (Approved)

**HLD-PREC-001 through HLD-PREC-016: Approved.** Initially support USD as accounting currency, while retaining currency identity and rejecting implicit cross-currency arithmetic. `Money` is a nonnegative USD magnitude at two decimal places; `AccountBalance` is a signed financial position. `SecurityQuantity` and `UnitPrice` are distinct immutable decimal value concepts, each supporting up to eight decimal places. Quantity direction is explicit.

| Financial concept | Precision | SQLite storage |
|---|---|---|
| Ordinary USD monetary amount | 2 decimal places | INTEGER scaled by 100 |
| Investment quantity | Up to 8 decimal places | Canonical decimal TEXT |
| Security unit price | Up to 8 decimal places | Canonical decimal TEXT |
| Calculated account balance | Signed, currency-aware | Derived from authoritative records |

Reject fractional-cent monetary values at transaction boundaries and any value that cannot be represented exactly at its required scale. Retain available decimal precision through intermediate calculations; derived final monetary amounts use `MidpointRounding.ToEven` unless a specific financial rule overrides it. Institution-reported settlement amounts remain authoritative and are not silently replaced by recalculations. Security valuations respect `PriceConvention`, including percent-of-face-value quotes; settlement and market valuation remain separate. Detect overflow and reject unrepresentable values. Account transaction amounts and their component totals reconcile **exactly**, without tolerances. Preserve original imported values in provenance and audit records.

### 29. Remaining Detailed-Design and Traceability Work

These are **not unresolved high-level architectural decisions**:

1. Final SQL DDL, foreign-key/index definitions, migration scripts, and concrete repository/Unit of Work contracts.
2. Exact cross-aggregate validation algorithms, especially sweep holdings and liability/escrow transactions.
3. Reconciliation downstream invalidation algorithm and detailed statement matching.
4. Import batch/provenance schema and duplicate matching criteria, including check reference numbers.
5. HLD-TXN-033–035 and HLD-IMP-001–004 reference-number design amendments: FRD behavior is approved, but these specific HLD IDs have not received separate explicit approval.
6. Exact theme resources, preference settings file schema/path, list zoom boundary behavior, DPI configuration verification, and ViewModel lifetimes.
7. Backup scheduling, retention, optional encryption, log retention, recovery UI, and detailed security threat model.
8. Full item-by-item traceability against the latest authoritative `ConceptualDesign.md` FRD. The FRD was not attached for this consolidation; therefore a complete independent FRD audit is **not claimed**.
9. Coding agent assignments require explicit scope and acceptance criteria; approval of this HLD is not blanket authorization to implement the whole application.

### 30. Consolidated Approval and Revision Record

| Baseline | Description | Decision |
|---|---|---|
| 1.6 | Cross-cutting services, HLD-XC-001–018 | Approved |
| 1.7 | Account balance conventions and ComponentKind validation, HLD-BAL-001–011 and HLD-COMP-029–043 | Approved |
| 1.8 | Brokerage sweep treatment and FinancialEvent relationships, HLD-INV-021 and HLD-EVT-001–016 | Approved |
| 1.9 | Financial precision, HLD-PREC-001–016 | Approved |
| **2.0** | Consolidated architectural baseline; superseded statements reconciled; remaining detailed-design items identified | **Approved architectural decisions consolidated** |

**Baseline control:** Financial Tracker 1.0 HLD-001 v2.0 is the approved high-level architecture. Approved requirements are binding. Proposed implementation details and the remaining-work register are not independently approved designs. Changes to approved decisions require a documented revision.
